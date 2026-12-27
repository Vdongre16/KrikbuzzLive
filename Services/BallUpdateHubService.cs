
using System.Collections.Concurrent;
using System.Threading.Channels;
using KrikbuzzLive.API.Model;

namespace KrikbuzzLive.API.Services
{
    public class BallUpdateHubService
    {
        private readonly ConcurrentDictionary<
            string,
            ConcurrentDictionary<Guid, Channel<(string Type, Ball Ball)>>> _subscribers = new();

        public (Guid Id, ChannelReader<(string Type, Ball Ball)> Reader)
            Subscribe(string matchId)
        {
            var id = Guid.NewGuid();

            var channel = Channel.CreateUnbounded<(string Type, Ball Ball)>();

            var matchSubscribers = _subscribers.GetOrAdd(
                matchId,
                _ => new ConcurrentDictionary<Guid, Channel<(string Type, Ball Ball)>>());

            matchSubscribers[id] = channel;

            return (id, channel.Reader);
        }

        public void Unsubscribe(string matchId, Guid id)
        {
            if (_subscribers.TryGetValue(matchId, out var subscribers))
            {
                if (subscribers.TryRemove(id, out var channel))
                {
                    channel.Writer.TryComplete();
                }
            }
        }

        public void Publish(Ball ball)
        {
            PublishUpdate("ball", ball);
        }

        public void PublishCommentary(Ball ball)
        {
            PublishUpdate("commentary", ball);
        }

        private void PublishUpdate(string type, Ball ball)
        {
            if (_subscribers.TryGetValue(ball.MatchId, out var subscribers))
            {
                foreach (var subscriber in subscribers.Values)
                {
                    subscriber.Writer.TryWrite((type, ball));
                }
            }
        }
    }
}
