using System.ComponentModel.DataAnnotations;

namespace KrikbuzzLive.API.Model.DTO
{
    public class ChatMessageRequest
    {
        [Required(ErrorMessage = "Message cannot be empty.")]
        [StringLength(500, MinimumLength = 1,
            ErrorMessage = "Message must be between 1 and 500 characters.")]
        public string Text { get; set; } = string.Empty;
    }
}
