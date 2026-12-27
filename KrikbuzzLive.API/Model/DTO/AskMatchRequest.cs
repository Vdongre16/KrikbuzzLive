
using System.ComponentModel.DataAnnotations;

namespace KrikbuzzLive.API.Model.DTO
{
    public class AskMatchRequest
    {
        [Required(ErrorMessage = "Question is required.")]
        [StringLength(500, MinimumLength = 3,
            ErrorMessage = "Question must be between 3 and 500 characters.")]
        public string Question { get; set; } = string.Empty;
    }
}
