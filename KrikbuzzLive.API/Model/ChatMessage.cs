
using System.ComponentModel.DataAnnotations;

namespace KrikbuzzLive.API.Model
{
    public class ChatMessage
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string MatchId { get; set; } = "demo";

        [Required]
        [MaxLength(500)]
        public string Text { get; set; } = string.Empty;

        public bool IsApproved { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
