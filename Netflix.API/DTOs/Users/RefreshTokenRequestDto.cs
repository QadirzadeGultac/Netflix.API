using System.ComponentModel.DataAnnotations;

namespace Netflix.API.DTOs.Users
{
    public class RefreshTokenRequestDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
