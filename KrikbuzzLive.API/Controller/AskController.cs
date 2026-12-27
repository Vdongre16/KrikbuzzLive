
using KrikbuzzLive.API.Model.DTO;
using KrikbuzzLive.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KrikbuzzLive.API.Controllers
{
    [Route("api/matches/{matchId}/ask")]
    [ApiController]
    [Authorize(Roles = "Fan")]
    public class AskController : ControllerBase
    {
        private readonly AskMatchService _askMatchService;

        public AskController(AskMatchService askMatchService)
        {
            _askMatchService = askMatchService;
        }

        [HttpPost]
        public async Task<IActionResult> AskMatch(
            string matchId,
            [FromBody] AskMatchRequest request)
        {
            var answer = await _askMatchService.Ask(
                matchId,
                request.Question);

            if (answer == "Match not found.")
                return NotFound(new { message = answer });

            return Ok(new
            {
                question = request.Question,
                answer = answer
            });
        }
    }
}
