
using KrikbuzzLive.API.Data;
using KrikbuzzLive.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace KrikbuzzLive.API.Controllers
{
    [Route("ws")]
    [ApiController]
    public class WebSocketController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly BallUpdateHubService _hub;

        public WebSocketController(
            ApplicationDbContext context,
            BallUpdateHubService hub)
        {
            _context = context;
            _hub = hub;
        }

        [HttpGet]
        public async Task Get(
            [FromQuery] string matchId,
            [FromQuery] int since = 0)
        {
            if (!HttpContext.WebSockets.IsWebSocketRequest)
            {
                HttpContext.Response.StatusCode = 400;
                return;
            }

            if (string.IsNullOrWhiteSpace(matchId) || since < 0)
            {
                HttpContext.Response.StatusCode = 400;
                return;
            }

            using var socket =
                await HttpContext.WebSockets.AcceptWebSocketAsync();

            var subscription = _hub.Subscribe(matchId);
            int lastSent = since;

            try
            {
                var previousBalls = await _context.Balls
                    .Where(b => b.MatchId == matchId && b.Seq > since)
                    .OrderBy(b => b.Seq)
                    .ToListAsync(HttpContext.RequestAborted);

                foreach (var ball in previousBalls)
                {
                    await SendBall(socket, ball);
                    lastSent = ball.Seq;
                }

                await foreach (var update in subscription.Reader.ReadAllAsync(
                    HttpContext.RequestAborted))
                {
                    if (update.Type == "ball")
                    {
                        if (update.Ball.Seq <= lastSent)
                            continue;

                        await SendBall(socket, update.Ball);
                        lastSent = update.Ball.Seq;
                    }
                    else if (update.Type == "commentary")
                    {
                        // Commentary updates belong to an existing ball.
                        await SendUpdate(socket, update.Type, update.Ball);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Client disconnected.
            }
            catch (WebSocketException)
            {
                // Connection closed.
            }
            finally
            {
                _hub.Unsubscribe(matchId, subscription.Id);

                if (socket.State == WebSocketState.Open)
                {
                    await socket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Connection closed",
                        CancellationToken.None);
                }
            }
        }

        private async Task SendBall(
            WebSocket socket,
            KrikbuzzLive.API.Model.Ball ball)
        {
            await SendUpdate(socket, "ball", ball);
        }

        private async Task SendUpdate(
            WebSocket socket,
            string type,
            KrikbuzzLive.API.Model.Ball ball)
        {
            var message = JsonSerializer.Serialize(new
            {
                type = type,
                id = ball.Id,
                matchId = ball.MatchId,
                seq = ball.Seq,
                innings = ball.Innings,
                overNumber = ball.OverNumber,
                ballNumber = ball.BallNumber,
                batsman = ball.Batsman,
                bowler = ball.Bowler,
                runs = ball.Runs,
                extras = ball.Extras,
                isWicket = ball.IsWicket,
                isLegalDelivery = ball.IsLegalDelivery,
                commentary = ball.Commentary
            });

            var bytes = Encoding.UTF8.GetBytes(message);

            await socket.SendAsync(
                new ArraySegment<byte>(bytes),
                WebSocketMessageType.Text,
                true,
                HttpContext.RequestAborted);
        }
    }
}
