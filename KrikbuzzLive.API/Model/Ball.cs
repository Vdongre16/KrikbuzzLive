using System.ComponentModel.DataAnnotations;

namespace KrikbuzzLive.API.Model
{
    public class Ball
    {
        public int Id { get; set; }

        public string MatchId { get; set; } = "demo";

        public int Seq { get; set; }

        [Range(1, 2, ErrorMessage = "Innings must be 1 or 2.")]
        public int Innings { get; set; }

        [Range(1, 100, ErrorMessage = "Over number must be between 1 and 100.")]
        public int OverNumber { get; set; }

        [Range(1, 6, ErrorMessage = "Ball number must be between 1 and 6.")]
        public int BallNumber { get; set; }

        [Required(ErrorMessage = "Batsman name is required.")]
        public string Batsman { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bowler name is required.")]
        public string Bowler { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Runs cannot be negative.")]
        public int Runs { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Extras cannot be negative.")]
        public int Extras { get; set; }

        public bool IsWicket { get; set; }

        public bool IsLegalDelivery { get; set; } = true;

        public string? Commentary { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [RegularExpression("^(None|Wide|NoBall|Bye|LegBye)$", ErrorMessage = "Invalid extra type.")]
        public string ExtraType { get; set; } = "None";
    }
}
