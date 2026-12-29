using System.ComponentModel.DataAnnotations;

namespace Netflix.API.DTOs.CardData
{
    public class CreateCardDataDto
    {
        [Required]
        public string CardToken { get; set; } = string.Empty;

        [Required]
        [StringLength(4, MinimumLength = 4)]
        public string LastFourDigits { get; set; } = string.Empty;

        [Required]
        public string CardBrand { get; set; } = string.Empty;

        [Range(1, 12)]
        public int ExpMonth { get; set; }

        [Range(2026, 2100)]
        public int ExpYear { get; set; }
    }
}