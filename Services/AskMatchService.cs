
using KrikbuzzLive.API.Data;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;
using System.Text.Json;

namespace KrikbuzzLive.API.Services
{
    public class AskMatchService
    {
        private readonly ApplicationDbContext _context;
        private readonly HttpClient _httpClient;

        public AskMatchService(
            ApplicationDbContext context,
            HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }

        public async Task<string> Ask(string matchId, string question)
        {
            var match = await _context.Matches
                .FirstOrDefaultAsync(m => m.Id == matchId);

            if (match == null)
                return "Match not found.";

            var balls = await _context.Balls
                .Where(b => b.MatchId == matchId)
                .OrderBy(b => b.Seq)
                .ToListAsync();

            if (!balls.Any())
                return "No match data is available yet.";

            var scoreboard = Enumerable.Range(1, 2).Select(innings =>
            {
                var inningsBalls = balls
                    .Where(b => b.Innings == innings).ToList();

                int legalBalls = inningsBalls.Count(b => b.IsLegalDelivery);
                long runs = inningsBalls.Sum(b => (long)b.Runs + b.Extras);
                int wickets = inningsBalls.Count(b => b.IsWicket);

                return new
                {
                    Innings = innings,
                    Runs = runs,
                    Wickets = wickets,
                    Overs = $"{legalBalls / 6}.{legalBalls % 6}"
                };
            });

            var recentBalls = balls
                .TakeLast(12)
                .Select(b => new
                {
                    b.Innings,
                    b.OverNumber,
                    b.BallNumber,
                    b.Batsman,
                    b.Bowler,
                    b.Runs,
                    b.Extras,
                    b.IsWicket,
                    b.Commentary
                });

            var matchData = new
            {
                match.Team1,
                match.Team2,
                Scoreboard = scoreboard,
                RecentBalls = recentBalls
            };
            // Reject questions about information not stored in match data.
            string[] unsupportedTopics =
            {
                "toss",
                "venue",
                "stadium",
                "umpire",
                "man of the match",
                "player of the match",
                "who won"
};

            if (unsupportedTopics.Any(topic =>
                question.Contains(topic, StringComparison.OrdinalIgnoreCase)))
            {
                return "This information is not available in the match data.";
            }


            string dataJson = JsonSerializer.Serialize(matchData);
            if (question.Contains("score", StringComparison.OrdinalIgnoreCase) ||
                question.Contains("runs", StringComparison.OrdinalIgnoreCase))
            {
                var scoreText = string.Join(" | ",
                    scoreboard.Select(s =>
                        $"{(s.Innings == 1 ? match.Team1 : match.Team2)}: " +
                        $"{s.Runs}/{s.Wickets} ({s.Overs} overs)"));

                return scoreText;
            }

            var requestBody = new
            {
                model = "qwen2.5-coder-3b-instruct",
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = "You are a cricket match assistant. Answer strictly using the supplied match data. Never guess, assume, or invent any information. If a question asks about information not explicitly present in the supplied data, such as toss winner, venue, or match winner, respond: 'This information is not available in the match data.' Never calculate or change the supplied scoreboard values. Always use the exact runs and wickets provided. Keep answers short and simple."
                    },
                    new
                    {
                        role = "user",
                        content = $"Match data:\n{dataJson}\n\nQuestion: {question}"
                    }
                },
                temperature = 0.2,
                max_tokens = 150
            };

            try
            {
                var response = await _httpClient.PostAsJsonAsync(
                    "http://localhost:1234/v1/chat/completions",
                    requestBody);

                response.EnsureSuccessStatusCode();

                var result = await response.Content
                    .ReadFromJsonAsync<JsonElement>();

                return result
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString() ?? "Unable to generate an answer.";
            }
            catch (Exception)
            {
                return "The match assistant is temporarily unavailable. Please try again.";
            }
        }
    }
}

