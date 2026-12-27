
using KrikbuzzLive.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KrikbuzzLive.API.Controllers
{
    [Route("api/matches/{matchId}/scoreboard")]
    [ApiController]
    public class ScoreboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ScoreboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetScoreboard(string matchId)
        {
            var matchExists = await _context.Matches
                .AnyAsync(m => m.Id == matchId);

            if (!matchExists)
            {
                return NotFound("Match not found.");
            }

            var balls = await _context.Balls
                .Where(b => b.MatchId == matchId)
                .ToListAsync();

            var scoreboard = Enumerable.Range(1, 2)
                .Select(innings =>
                {
                    var inningsBalls = balls
                        .Where(b => b.Innings == innings)
                        .ToList();

                    long totalRuns = inningsBalls.Sum(b => (long)b.Runs + b.Extras);
                    int totalWickets = inningsBalls.Count(b => b.IsWicket);
                    long totalExtras = inningsBalls.Sum(b => (long)b.Extras);

                    int legalBalls = inningsBalls.Count(b => b.IsLegalDelivery);

                    int overs = legalBalls / 6;
                    int ballsInOver = legalBalls % 6;

                    double runRate = legalBalls > 0
                        ? Math.Round(totalRuns / (legalBalls / 6.0), 2)
                        : 0;

                    return new
                    {
                        Innings = innings,
                        TotalRuns = totalRuns,
                        TotalWickets = totalWickets,
                        TotalExtras = totalExtras,
                        LegalBalls = legalBalls,
                        Overs = $"{overs}.{ballsInOver}",
                        RunRate = runRate
                    };
                })
                .ToList();

            return Ok(new
            {
                MatchId = matchId,
                Scoreboard = scoreboard
            });
        }
    }
}
