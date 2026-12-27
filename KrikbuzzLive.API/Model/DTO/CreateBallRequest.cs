using System;
using System.ComponentModel.DataAnnotations;

namespace KrikbuzzLive.API.Model.DTO
{
    public class CreateBallRequest : IValidatableObject
    {
        [Range(1, 2, ErrorMessage = "Innings must be 1 or 2.")]
        public int Innings { get; set; }

        //[Range(1, 100, ErrorMessage = "Over number must be between 1 and 100.")]
        //public int OverNumber { get; set; }

        //[Range(1, 6, ErrorMessage = "Ball number must be between 1 and 6.")]
        //public int BallNumber { get; set; }

        [Required(ErrorMessage = "Batsman name is required.")]
        [StringLength(50, MinimumLength = 2)]   
        public string Batsman { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bowler name is required.")]
        [StringLength(50, MinimumLength = 2)]
        public string Bowler { get; set; } = string.Empty;

        [Range(0, 6, ErrorMessage = "Runs must be between 0 and 6.")]
        public int Runs { get; set; }

        [Range(0, 7, ErrorMessage = "Extras must be between 0 and 7.")]
        public int Extras { get; set; }

        public bool IsWicket { get; set; }

        public bool IsLegalDelivery { get; set; } = true;

        public string? Commentary { get; set; }

        [RegularExpression("^(?i:None|Wide|NoBall|Bye|LegBye)$", ErrorMessage = "Invalid extra type.")]
        public string ExtraType { get; set; } = "None";


        public IEnumerable<ValidationResult> Validate(
    ValidationContext validationContext)
        {
            bool isWide = string.Equals(
                ExtraType, "Wide", StringComparison.OrdinalIgnoreCase);

            bool isNoBall = string.Equals(
                ExtraType, "NoBall", StringComparison.OrdinalIgnoreCase);

            bool isNone = string.Equals(
                ExtraType, "None", StringComparison.OrdinalIgnoreCase);

            bool isBye = string.Equals(
                ExtraType, "Bye", StringComparison.OrdinalIgnoreCase);

            bool isLegBye = string.Equals(
                ExtraType, "LegBye", StringComparison.OrdinalIgnoreCase);

            if ((isWide || isNoBall) && IsLegalDelivery)
            {
                yield return new ValidationResult(
                    "Wide and NoBall cannot be legal deliveries.",
                    new[] { nameof(IsLegalDelivery) });
            }

            if (isNone && Extras > 0)
            {
                yield return new ValidationResult(
                    "Extras must be 0 when ExtraType is None.",
                    new[] { nameof(Extras) });
            }

            if ((isWide || isNoBall) && Extras < 1)
            {
                yield return new ValidationResult(
                    "Wide and NoBall must have at least 1 extra run.",
                    new[] { nameof(Extras) });
            }

            if ((isBye || isLegBye) && Runs > 0)
            {
                yield return new ValidationResult(
                    "Runs must be 0 for Bye and LegBye deliveries.",
                    new[] { nameof(Runs) });
            }
        }
    }
}
