
namespace KrikbuzzLive.API.Model
{
    public class Match
    {
        public string Id { get; set; } = "demo";

        public string Team1 { get; set; } = string.Empty;

        public string Team2 { get; set; } = string.Empty;

        public string Status { get; set; } = "Live";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
