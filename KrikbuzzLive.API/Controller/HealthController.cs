
using Microsoft.AspNetCore.Mvc;

namespace KrikbuzzLive.API.Controllers
{
    [ApiController]
    [Route("api/health")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetHealth()
        {
            return Ok(new
            {
                status = "ok"
            });
        }
    }
}
