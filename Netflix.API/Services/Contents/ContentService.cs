using Netflix.API.DTOs.Contents;
using Netflix.API.Repositories.Contents;

namespace Netflix.API.Services.Contents
{
    public class ContentService
    {
        private readonly ContentRepository _content;

        public ContentService(ContentRepository content)
        {
            _content = content;
        }

        public async Task<ContentResponseDto> CreateAsync(CreateContentDto dto)
        {
            var content = new Models.Contents
            {
                Name = dto.Name,
                Descriptions = dto.Descriptions,
                ContentType = dto.ContentType,
                ReleaseYear = dto.ReleaseYear,
                DurationMinutes = dto.DurationMinutes,
                AgeRating = dto.AgeRating,
                Language = dto.Language,
                ThumbnailUrl = dto.ThumbnailUrl,
                TrailerUrl = dto.TrailerUrl,
                VideoUrl = dto.VideoUrl,
                Rating = 0,
                CreatedAt = DateTime.UtcNow,
            };
            await _content.AddAsync(content);
            return MapToDto(content);
        }

        public async Task<List<ContentResponseDto>> GetAllAsync()
        {
            var content = await _content.GetAllAsync();
            return content.Select(x => MapToDto(x)).ToList();
        }

        public async Task<ContentResponseDto> GetByIdAsync(string id)
        {
            var contetns = await _content.GetByIdAsync(id);
            if(contetns == null)
            {
                throw new KeyNotFoundException("Kontent tapılmadı.");
            }

            return MapToDto(contetns);
        }

        public async Task<ContentResponseDto> UpdateAsync(string id, UpdateContentDto dto)
        {
            var content = await _content.GetByIdAsync(id);
            if(content == null)
            {
                throw new KeyNotFoundException("Kontent tapılmadı.");
            }

            content.Name = dto.Name;
            content.Descriptions = dto.Descriptions;
            content.ContentType = dto.ContentType;
            content.ReleaseYear = dto.ReleaseYear;
            content.DurationMinutes = dto.DurationMinutes;
            content.AgeRating = dto.AgeRating;
            content.Language = dto.Language;
            content.ThumbnailUrl = dto.ThumbnailUrl;
            content.TrailerUrl = dto.TrailerUrl;
            content.VideoUrl = dto.VideoUrl;

            await _content.UpdateAsync(content);
            return MapToDto(content);
        }

        public async Task DeleteAsync(string id)
        {
            var content = await _content.GetByIdAsync(id);
            if( content == null )
            {
                throw new KeyNotFoundException("Kontent tapılmadı.");
            }
             await _content.DeleteAsync(content);
        }

        private static ContentResponseDto MapToDto(Models.Contents content)
        {
            return new ContentResponseDto
            {
                Id = content.Id,
                Name = content.Name,
                Descriptions = content.Descriptions,
                ContentType = content.ContentType,
                ReleaseYear = content.ReleaseYear,
                DurationMinutes = content.DurationMinutes,
                AgeRating = content.AgeRating,
                Language = content.Language,
                ThumbnailUrl = content.ThumbnailUrl,
                TrailerUrl = content.TrailerUrl,
                Rating = content.Rating
            };
        }
    }
}
