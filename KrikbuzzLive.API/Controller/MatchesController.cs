using KrikbuzzLive.API.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KrikbuzzLive.API.Data;

namespace KrikbuzzLive.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MatchesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetMatches()
        {
            var matches = await _context.Matches.ToListAsync();

            return Ok(matches);
        }



        [HttpPost]
        public async Task<IActionResult> CreateMatch(Match match)
        {
            _context.Matches.Add(match);

            await _context.SaveChangesAsync();

            return Ok(match);
        }

    }
}
