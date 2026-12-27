
using KrikbuzzLive.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KrikbuzzLive.API.Controllers
{
    [Route("api/leaderboard")]
    [ApiController]
    public class LeaderboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LeaderboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetLeaderboard()
        {
            var leaderboard = await _context.Predictions
                .GroupBy(p => p.UserId)
                .Select(group => new
                {
                    UserId = group.Key,
                    TotalPoints = group.Sum(p => p.Points)
                })
                .OrderByDescending(p => p.TotalPoints)
                .ThenBy(p => p.UserId)
                .Join(
                    _context.Users,
                    prediction => prediction.UserId,
                    user => user.Id,
                    (prediction, user) => new
                    {
                        user.Id,
                        user.Name,
                        prediction.TotalPoints
                    })
                .ToListAsync();

            var rankedLeaderboard = leaderboard
                .Select((player, index) => new
                {
                    Rank = index + 1,
                    player.Id,
                    player.Name,
                    player.TotalPoints
                })
                .ToList();

            return Ok(rankedLeaderboard);
        }
    }
}
