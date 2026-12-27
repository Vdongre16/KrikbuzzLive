
//using Azure.Core;
using KrikbuzzLive.API.Data;
using KrikbuzzLive.API.Model;
using KrikbuzzLive.API.Model.DTO;
using KrikbuzzLive.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace KrikbuzzLive.API.Controllers
{
    [Route("api/matches/{matchId}/balls")]
    [ApiController]
    public class BallsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly PredictionScoringService _scoringService;

        public BallsController(ApplicationDbContext context, PredictionScoringService scoringService)
        {
            _context = context;
            _scoringService = scoringService;
        }

        [HttpGet]
        public async Task<IActionResult> GetBalls(
            string matchId,
            [FromQuery] int since = 0)
        {
            var balls = await _context.Balls
                .Where(b => b.MatchId == matchId && b.Seq > since)
                .OrderBy(b => b.Seq)
                .ToListAsync();

            return Ok(new { balls });
        }



        [HttpPost]
        public async Task<IActionResult> CreateBall(
            string matchId,
            [FromBody] CreateBallRequest request)
        {
            var matchExists = await _context.Matches
                .AnyAsync(m => m.Id == matchId);

            if (!matchExists)
            {
                return NotFound("Match not found.");
            }

            var lastSeq = await _context.Balls
                .Where(b => b.MatchId == matchId)
                .Select(b => (int?)b.Seq)
                .MaxAsync() ?? 0;

            var legalBalls = await _context.Balls
            .Where(b => b.MatchId == matchId && b.Innings == request.Innings)
            .CountAsync(b => b.IsLegalDelivery);

            int overNumber = (legalBalls / 6) + 1;
            int ballNumber = (legalBalls % 6) + 1;

            var ball = new Ball
            {
                MatchId = matchId,
                Seq = lastSeq + 1,
                Innings = request.Innings,
                //OverNumber = request.OverNumber,
                //BallNumber = request.BallNumber,
                OverNumber = overNumber,
                BallNumber = ballNumber,
                ExtraType = request.ExtraType,
                Batsman = request.Batsman,
                Bowler = request.Bowler,
                Runs = request.Runs,
                Extras = request.Extras,
                IsWicket = request.IsWicket,
                IsLegalDelivery = request.IsLegalDelivery,
                Commentary = request.Commentary,
                CreatedAt = DateTime.UtcNow
            };

            _context.Balls.Add(ball);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx
                      && (sqlEx.Number == 2601 || sqlEx.Number == 2627))
            {
                return Conflict("Duplicate ball sequence number. Please try again.");
            }
            // Calculate prediction points when the over is completed
            await _scoringService.ScoreCompletedOver(
                matchId,
                request.Innings,
                ball.OverNumber
            );

            return Ok(ball);
        }
    }
}