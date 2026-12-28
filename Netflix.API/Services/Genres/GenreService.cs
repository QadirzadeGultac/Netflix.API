using Netflix.API.DTOs.Genres;
using Netflix.API.Repositories.Genres;

namespace Netflix.API.Services.Genres
{
    public class GenreService
    {
        private readonly GenreRepository _genreRepository;
        public GenreService (GenreRepository genreRepository)
        {
            _genreRepository = genreRepository;
        }
        public async Task<GenreResponseDto> CreateAsync(CreateGenreDto dto)
        {
            var genre = new Models.Genres
            {
                Genre = dto.Genre.Trim()
            };
            await _genreRepository.AddAsync(genre);
            return new GenreResponseDto
            {
                Id = genre.Id,
                Genre = genre.Genre
            };
        }

        public async Task<List<GenreResponseDto>> GetAllAsync()
        {
            var genres = await _genreRepository.GetAllAsync();
            return genres.Select(g => new GenreResponseDto { Id = g.Id, Genre = g.Genre }).ToList();
        }

        public async Task<GenreResponseDto?> GetByIdAsync(string id)
        {
            var genre = await _genreRepository.GetByIdAsync(id);
            if(genre == null)
            {
                return null;
            }
            return new GenreResponseDto
            {
                Id = genre.Id,
                Genre = genre.Genre
            };
        }

        public async Task<bool> UpdateAsync(string id, UpdateGenreDto dto)
        {
            var genre = await _genreRepository.GetByIdAsync(id);
            if(genre == null)
            {
                return false;
            }

            genre.Genre = dto.Genre.Trim();
            await _genreRepository.UpdateAsync(genre);
            return true;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var genre = await _genreRepository.GetByIdAsync(id);
            
            if(genre == null)
            {
                return false;
            }

            await _genreRepository.DeleteAsync(genre);
            return true;
        }
    }
}
