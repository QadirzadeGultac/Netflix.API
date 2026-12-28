using Netflix.API.DTOs.ContentGenres;
using Netflix.API.Repositories.ContentGenres;

namespace Netflix.API.Services.ContentGenres
{
    public class ContentGenreService
    {
        private readonly ContentGenreRepository _contentGenreRepository;

        public ContentGenreService(ContentGenreRepository contentGenreRepository)
        {
            _contentGenreRepository = contentGenreRepository;
        }

        public async Task<ContentGenreResponseDto> CreateAsync(AddContentGenreDto dto)
        {
            var contentGenre = new Models.ContentGenres
            {
                ContentId = dto.ContentId,
                GenreId = dto.GenreId
            };

            await _contentGenreRepository.AddAsync(contentGenre);

            var result = await _contentGenreRepository.GetByIdAsync(contentGenre.Id);

            return new ContentGenreResponseDto
            {
                Id = contentGenre.Id,
                ContentId = contentGenre.ContentId,
                Content = result?.Content?.Name ?? string.Empty,
                GenreId = contentGenre.GenreId,
                GenreName = result?.Genre?.Genre ?? string.Empty
            };
        }

        public async Task<List<ContentGenreResponseDto>> GetAllAsync()
        {
            var contentGenres = await _contentGenreRepository.GetAllAsync();

            return contentGenres.Select(cg => new ContentGenreResponseDto
            {
                Id = cg.Id,
                ContentId = cg.ContentId,
                Content = cg.Content?.Name ?? string.Empty,
                GenreId = cg.GenreId,
                GenreName = cg.Genre?.Genre ?? string.Empty
            }).ToList();
        }

        public async Task<ContentGenreResponseDto?> GetByIdAsync(string id)
        {
            var contentGenre = await _contentGenreRepository.GetByIdAsync(id);

            if (contentGenre == null)
            {
                return null;
            }

            return new ContentGenreResponseDto
            {
                Id = contentGenre.Id,
                ContentId = contentGenre.ContentId,
                Content = contentGenre.Content?.Name ?? string.Empty,
                GenreId = contentGenre.GenreId,
                GenreName = contentGenre.Genre?.Genre ?? string.Empty
            };
        }
        public async Task<List<ContentGenreResponseDto>> GetByContentIdAsync(string contentId)
        {
            var contentGenres = await _contentGenreRepository.GetByContentIdAsync(contentId);

            return contentGenres.Select(cg => new ContentGenreResponseDto
            {
                Id = cg.Id,
                ContentId = cg.ContentId,
                Content = cg.Content?.Name ?? string.Empty,
                GenreId = cg.GenreId,
                GenreName = cg.Genre?.Genre ?? string.Empty
            }).ToList();
        }
        public async Task<bool> DeleteAsync(string id)
        {
            var contentGenre = await _contentGenreRepository.GetByIdAsync(id);

            if (contentGenre == null)
            {
                return false;
            }

            await _contentGenreRepository.DeleteAsync(contentGenre);
            return true;
        }
    }
}