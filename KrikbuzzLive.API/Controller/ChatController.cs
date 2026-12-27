using KrikbuzzLive.API.Data;
using KrikbuzzLive.API.Model;
using KrikbuzzLive.API.Model.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Collections.Concurrent;
using KrikbuzzLive.API.Services;

namespace KrikbuzzLive.API.Controllers
{
    [Route("api/matches/{matchId}/chat")]
    [ApiController]
    [Authorize(Roles = "Fan")]
    public class ChatController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly OpenAIModerationService _moderationService;
        private static readonly ConcurrentDictionary<int, List<DateTime>>
        UserMessageTimes = new();

        public ChatController(ApplicationDbContext context, OpenAIModerationService moderationService)
        {
            _context = context;
            _moderationService = moderationService;
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(string matchId, ChatMessageRequest request)
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
                return Unauthorized();

            var matchExists = await _context.Matches
                .AnyAsync(m => m.Id == matchId);

            if (!matchExists)
                return NotFound("Match not found.");
            var now = DateTime.UtcNow;

            var messageTimes = UserMessageTimes.GetOrAdd(
                userId, _ => new List<DateTime>());

            lock (messageTimes)
            {
                messageTimes.RemoveAll(time =>
                    (now - time).TotalSeconds >= 10);

                if (messageTimes.Count >= 5)
                {
                    return StatusCode(429, new
                    {
                        message = "You can send only 5 messages every 10 seconds."
                    });
                }

                messageTimes.Add(now);
            }

            bool isSafe = await _moderationService.IsMessageSafe(request.Text);

            if (!isSafe)
            {
                return UnprocessableEntity(new
                {
                    message = "Your message was rejected because it violates chat guidelines."
                });
            }

            var message = new ChatMessage
            {
                UserId = userId,
                MatchId = matchId,
                Text = request.Text.Trim(),
                IsApproved = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(message);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Chat message sent successfully.",
                chatMessage = message
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetMessages(string matchId)
        {
            var matchExists = await _context.Matches
                .AnyAsync(m => m.Id == matchId);

            if (!matchExists)
                return NotFound("Match not found.");

            var messages = await _context.ChatMessages
                .Where(m => m.MatchId == matchId && m.IsApproved)
                .OrderBy(m => m.CreatedAt)
                .Select(m => new
                {
                    m.Id,
                    m.UserId,
                    m.MatchId,
                    m.Text,
                    m.CreatedAt
                })
                .ToListAsync();

            return Ok(messages);
        }
    }
}