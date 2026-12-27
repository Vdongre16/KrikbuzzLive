
using KrikbuzzLive.API.Data;
using KrikbuzzLive.API.Model;
using Microsoft.EntityFrameworkCore;


namespace KrikbuzzLive.API.Services
{
    public class BallSimulatorService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<BallSimulatorService> _logger;
        private readonly BallUpdateHubService _ballUpdateHub;

        public BallSimulatorService(
            IServiceScopeFactory scopeFactory,
            ILogger<BallSimulatorService> logger,
            BallUpdateHubService ballUpdateHub)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _ballUpdateHub = ballUpdateHub;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            _logger.LogInformation("Ball Simulator Started.");

            await EnsureDemoMatchExists(stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(
                        TimeSpan.FromSeconds(3),
                        stoppingToken);

                    await GenerateBall(stoppingToken);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex, "Error generating demo ball.");
                }
            }
        }

        private async Task EnsureDemoMatchExists(
            CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var matchExists = await context.Matches
                .AnyAsync(m => m.Id == "demo", cancellationToken);

            if (!matchExists)
            {
                var match = new Match
                {
                    Id = "demo",
                    Team1 = "India",
                    Team2 = "Australia",
                    Status = "Live",
                    CreatedAt = DateTime.UtcNow
                };

                context.Matches.Add(match);

                await context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Demo match created.");
            }
        }

        private async Task GenerateBall(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var scoringService = scope.ServiceProvider
                .GetRequiredService<PredictionScoringService>();

            int lastSeq = await context.Balls
                .Where(b => b.MatchId == "demo")
                .Select(b => (int?)b.Seq)
                .MaxAsync(cancellationToken) ?? 0;

            int firstInningsLegalBalls = await context.Balls
                .Where(b => b.MatchId == "demo" && b.Innings == 1)
                .CountAsync(b => b.IsLegalDelivery, cancellationToken);

            int secondInningsLegalBalls = await context.Balls
                .Where(b => b.MatchId == "demo" && b.Innings == 2)
                .CountAsync(b => b.IsLegalDelivery, cancellationToken);

            int currentInnings =
                firstInningsLegalBalls >= 600 ? 2 : 1;

            int legalBalls = currentInnings == 1
                ? firstInningsLegalBalls
                : secondInningsLegalBalls;

            if (legalBalls >= 600)
            {
                _logger.LogInformation("Both innings completed.");
                return;
            }

            int runs = new[] { 0, 1, 2, 3, 4, 6 }[
                Random.Shared.Next(6)];

            bool wicket = Random.Shared.Next(20) == 0;

            var ball = new Ball
            {
                MatchId = "demo",
                Seq = lastSeq + 1,
                Innings = currentInnings,
                OverNumber = (legalBalls / 6) + 1,
                BallNumber = (legalBalls % 6) + 1,
                Batsman = "Virat Kohli",
                Bowler = "Pat Cummins",
                Runs = runs,
                Extras = 0,
                ExtraType = "None",
                IsWicket = wicket,
                IsLegalDelivery = true,
                Commentary = GenerateFallbackCommentary(
                    new Ball
                    {
                        Runs = runs,
                        IsWicket = wicket,
                        Batsman = "Virat Kohli",
                        Bowler = "Pat Cummins"
                    }),
                CreatedAt = DateTime.UtcNow
            };

           
            context.Balls.Add(ball);
            await context.SaveChangesAsync(cancellationToken);

            if (ball.IsLegalDelivery && ball.BallNumber == 6)
            {
                await scoringService.ScoreCompletedOver(
                    ball.MatchId,
                    ball.Innings,
                    ball.OverNumber);
            }
            _ballUpdateHub.Publish(ball);



            _logger.LogInformation(
                "Ball published. Sequence: {Seq}, Runs: {Runs}",
                ball.Seq,
                ball.Runs);

            
            _ = GenerateCommentaryInBackground(
                ball.Id,
                ball,
                cancellationToken);
        }

            private async Task GenerateCommentaryInBackground(
            int ballId,
            Ball ball,
            CancellationToken cancellationToken)
        {
            try
            {
                // Use a separate scope and DbContext for background work.
                await using var scope =
                    _scopeFactory.CreateAsyncScope();

                var context = scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();

                var commentaryService = scope.ServiceProvider
                    .GetRequiredService<OpenAICommentaryService>();

                // Generate AI commentary.
                string commentary =
                    await commentaryService.GenerateCommentary(ball);

                // Validate AI commentary.
                if (string.IsNullOrWhiteSpace(commentary) ||
                    !IsCommentaryConsistent(ball, commentary))
                {
                    _logger.LogWarning(
                        "Invalid AI commentary for ball {Seq}. Keeping fallback.",
                        ball.Seq);

                    return;
                }

                // Load saved ball and update its commentary.
                var savedBall = await context.Balls
                    .FirstOrDefaultAsync(
                        b => b.Id == ballId,
                        cancellationToken);

                if (savedBall == null)
                    return;

                savedBall.Commentary = commentary;

                await context.SaveChangesAsync(cancellationToken);

                // Publish commentary update separately.
                _ballUpdateHub.PublishCommentary(savedBall);

                _logger.LogInformation(
                    "AI commentary updated for ball {Seq}: {Commentary}",
                    ball.Seq,
                    commentary);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                // Application is shutting down.
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Background commentary failed for ball {Seq}. Fallback retained.",
                    ball.Seq);
            }
        }

        private bool IsCommentaryConsistent(
            Ball ball,
            string commentary)
        {
            string text = commentary.ToLowerInvariant();

            bool correctRuns = ball.Runs switch
            {
                0 => text.Contains("dot") ||
                     text.Contains("scoreless") ||
                     text.Contains("no runs") ||
                     text.Contains("no run"),

                1 => text.Contains("single") ||
                     text.Contains("one run") ||
                     text.Contains("1 run"),

                2 => text.Contains("two runs") ||
                     text.Contains("2 runs") ||
                     text.Contains("double"),

                3 => text.Contains("three runs") ||
                     text.Contains("3 runs") ||
                     text.Contains("three!"),

                4 => text.Contains("four") ||
                     text.Contains("boundary"),

                6 => text.Contains("six"),

                _ => text.Contains($"{ball.Runs} runs")
            };

            if (!correctRuns)
                return false;

            if (ball.IsWicket)
            {
                bool mentionsWicket =
                    text.Contains("wicket") ||
                    text.Contains("dismiss") ||
                    text.Contains("out!");

                if (!mentionsWicket)
                    return false;
            }

            return true;
        }

        private string GenerateFallbackCommentary(Ball ball)
        {
            if (ball.IsWicket)
            {
                return ball.Runs switch
                {
                    0 => $"Wicket! {ball.Batsman} is dismissed by {ball.Bowler}. No runs scored.",
                    4 => $"Wicket! {ball.Batsman} is dismissed, and four runs are recorded.",
                    6 => $"Wicket! {ball.Batsman} is dismissed, and six runs are recorded.",
                    _ => $"Wicket! {ball.Batsman} is dismissed, with {ball.Runs} runs recorded."
                };
            }

            return ball.Runs switch
            {
                0 => $"Dot ball! {ball.Bowler} keeps {ball.Batsman} scoreless.",
                1 => $"{ball.Batsman} takes one run.",
                2 => $"{ball.Batsman} collects two runs.",
                3 => $"{ball.Batsman} runs three!",
                4 => $"FOUR! {ball.Batsman} finds the boundary!",
                6 => $"SIX! {ball.Batsman} sends it over the boundary!",
                _ => $"{ball.Batsman} scores {ball.Runs} runs."
            };
        }
    }
}
