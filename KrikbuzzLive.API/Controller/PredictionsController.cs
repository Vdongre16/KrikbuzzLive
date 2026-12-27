
using KrikbuzzLive.API.Data;
using KrikbuzzLive.API.Model;
using KrikbuzzLive.API.Model.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace KrikbuzzLive.API.Controllers
{
    [Route("api/matches/{matchId}/predictions")]
    [ApiController]
    [Authorize(Roles = "Fan")]
    public class PredictionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PredictionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePrediction(
            string matchId,
            PredictionRequest request)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
                return Unauthorized();

            var matchExists = await _context.Matches
                .AnyAsync(m => m.Id == matchId);

            if (!matchExists)
                return NotFound("Match not found.");

            // Check whether the requested over has already started.
            int legalBalls = await _context.Balls
                .Where(b => b.MatchId == matchId &&
                            b.Innings == request.Innings)
                .CountAsync(b => b.IsLegalDelivery);

            int ballsNeededToStartOver = (request.Over - 1) * 6;

            if (legalBalls > ballsNeededToStartOver)
                return BadRequest("This over has already started. Predictions are locked.");

            // Only one prediction per user for each over.
            var existingPrediction = await _context.Predictions
                .AnyAsync(p =>
                    p.UserId == userId &&
                    p.MatchId == matchId &&
                    p.Innings == request.Innings &&
                    p.OverNumber == request.Over);

            if (existingPrediction)
                return Conflict("You have already predicted for this over.");

            var prediction = new Prediction
            {
                UserId = userId,
                MatchId = matchId,
                Innings = request.Innings,
                OverNumber = request.Over,
                Bucket = request.Bucket,
                Points = 0,
                CreatedAt = DateTime.UtcNow
            };

            _context.Predictions.Add(prediction);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Prediction submitted successfully.",
                prediction
            });
        }
    }
}
