
using System.ComponentModel.DataAnnotations;

namespace KrikbuzzLive.API.Model.DTO
{
    public class PredictionRequest
    {
        [Range(1, 2, ErrorMessage = "Innings must be 1 or 2.")]
        public int Innings { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Over must be at least 1.")]
        public int Over { get; set; }

        [Required]
        [RegularExpression("^(0-5|6-10|11\\+)$",
            ErrorMessage = "Bucket must be 0-5, 6-10, or 11+.")]
        public string Bucket { get; set; } = string.Empty;
    }
}
