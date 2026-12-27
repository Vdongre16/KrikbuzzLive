
using KrikbuzzLive.API.Data;
using Microsoft.EntityFrameworkCore;

namespace KrikbuzzLive.API.Services
{
    public class PredictionScoringService
    {
        private readonly ApplicationDbContext _context;

        public PredictionScoringService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task ScoreCompletedOver(
            string matchId, int innings, int overNumber)
        {
            // Get all balls from this over
            var balls = await _context.Balls
                .Where(b => b.MatchId == matchId
                    && b.Innings == innings
                    && b.OverNumber == overNumber)
                .ToListAsync();

            // An over is complete after 6 legal deliveries
            int legalBalls = balls.Count(b => b.IsLegalDelivery);

            if (legalBalls < 6)
                return;

            // Calculate total runs including extras
            int actualRuns = balls.Sum(b => b.Runs + b.Extras);

            string actualBucket = actualRuns <= 5
                ? "0-5"
                : actualRuns <= 10
                    ? "6-10"
                    : "11+";

            var predictions = await _context.Predictions
                .Where(p => p.MatchId == matchId
                    && p.Innings == innings
                    && p.OverNumber == overNumber)
                .ToListAsync();

            foreach (var prediction in predictions)
            {
                if (prediction.Bucket == actualBucket)
                {
                    prediction.Points = 10;
                }
                else if (AreAdjacent(prediction.Bucket, actualBucket))
                {
                    prediction.Points = 3;
                }
                else
                {
                    prediction.Points = 0;
                }
            }

            await _context.SaveChangesAsync();
        }

        private bool AreAdjacent(string first, string second)
        {
            var buckets = new[] { "0-5", "6-10", "11+" };

            int firstIndex = Array.IndexOf(buckets, first);
            int secondIndex = Array.IndexOf(buckets, second);

            return firstIndex >= 0
                && secondIndex >= 0
                && Math.Abs(firstIndex - secondIndex) == 1;
        }
    }
}
