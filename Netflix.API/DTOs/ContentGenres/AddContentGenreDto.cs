using System.ComponentModel.DataAnnotations;

namespace Netflix.API.DTOs.ContentGenres
{
    public class AddContentGenreDto
    {
        [Required]
        public string ContentId { get; set; } = string.Empty;

        [Required]
        public string GenreId { get; set; } = string.Empty;
    }
}
