using System.ComponentModel.DataAnnotations;

namespace Netflix.API.DTOs.Genres
{
    public class UpdateGenreDto
    {
        [Required]
        [MaxLength(50)]
        public string Genre { get; set; } = string.Empty;
    }
}
