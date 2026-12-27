
using System.ComponentModel.DataAnnotations;

namespace KrikbuzzLive.API.Model
{
    public class Prediction
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string MatchId { get; set; } = "demo";

        public int Innings { get; set; }

        public int OverNumber { get; set; }

        [Required]
        [MaxLength(10)]
        public string Bucket { get; set; } = string.Empty;

        public int Points { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
