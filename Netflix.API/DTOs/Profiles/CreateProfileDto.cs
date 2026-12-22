using System.ComponentModel.DataAnnotations;

namespace Netflix.API.DTOs.Profiles
{
    public class CreateProfileDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        public bool IsKids { get; set; }

        [StringLength(500)]
        public string AvatarUrl { get; set; } = string.Empty;

        [StringLength(4, MinimumLength = 4)]
        public string PinCode {  get; set; } = string.Empty;

    }
}
