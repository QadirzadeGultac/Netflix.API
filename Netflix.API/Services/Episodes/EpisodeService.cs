using Netflix.API.DTOs.Episodes;
using Netflix.API.Repositories.Contents;
using Netflix.API.Repositories.Episodes;

namespace Netflix.API.Services.Episodes
{
    public class EpisodeService
    {
        private readonly EpisodeRepository _episodeRepository;
        private readonly ContentRepository _contentRepository;

        public EpisodeService(EpisodeRepository episodeRepository, ContentRepository contentRepository)
        {
            _episodeRepository = episodeRepository;
            _contentRepository = contentRepository;
        }

        public async Task<EpisodeResponseDto?> CreateAsync(CreateEpisodeDto dto)
        {
            ValidateEpisode(
    dto.SeasonNumber,
    dto.EpisodeNumber,
    dto.Title,
    dto.DurationMinutes);
            var content = await _contentRepository.GetByIdAsync(dto.ContentId);
            if(content == null)
            {
                return null;
            }

            var episode = new Models.Episode
            {
                ContentId = dto.ContentId,
                SeasonNumber = dto.SeasonNumber,
                EpisodeNumber = dto.EpisodeNumber,
                Title = dto.Title.Trim(),
                Description = dto.Description,
                DurationMinutes = dto.DurationMinutes,
                VideoUrl = dto.VideoUrl,
                ThumbnailUrl = dto.ThumbnailUrl,
                ReleaseDate = dto.ReleaseDate
            };
            await _episodeRepository.AddAsync(episode);
            return MapToDto(episode);
        }
        public async Task<List<EpisodeResponseDto>> GetByContentIdAsync(string contentId)
        {
            var episodes = await _episodeRepository.GetByContentIdAsync(contentId);
            return episodes.Select(MapToDto).ToList();
        }

        public async Task<EpisodeResponseDto?> GetByIdAsync(string id)
        {
            var episode = await _episodeRepository.GetByIdAsync(id);
            if(episode == null)
            {
                return null;
            }
            return MapToDto(episode);
        }

        public async Task<EpisodeResponseDto?> UpdateAsync(string id, UpdateEpisodeDto dto)
        {
            var episode = await _episodeRepository.GetByIdAsync(id);
            ValidateEpisode(
    dto.SeasonNumber,
    dto.EpisodeNumber,
    dto.Title,
    dto.DurationMinutes);
            if (episode == null)
            {
                return null;
            }
            episode.SeasonNumber = dto.SeasonNumber;
            episode.EpisodeNumber = dto.EpisodeNumber;
            episode.Title = dto.Title.Trim();
            episode.Description = dto.Description;
            episode.DurationMinutes = dto.DurationMinutes;
            episode.VideoUrl = dto.VideoUrl;
            episode.ThumbnailUrl = dto.ThumbnailUrl;
            episode.ReleaseDate = dto.ReleaseDate;

            await _episodeRepository.UpdateAsync(episode);
            return MapToDto(episode);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var episode = await _episodeRepository.GetByIdAsync(id);
            if(episode == null)
            {
                return false;
            }
            await _episodeRepository.DeleteAsync(episode);
            return true;
        }

        private static EpisodeResponseDto MapToDto(Models.Episode episode)
        {
            return new EpisodeResponseDto
            {
                Id = episode.Id,
                ContentId = episode.ContentId,
                SeasonNumber = episode.SeasonNumber,
                EpisodeNumber = episode.EpisodeNumber,
                Title = episode.Title,
                Description = episode.Description,
                DurationMinutes = episode.DurationMinutes,
                VideoUrl = episode.VideoUrl,
                ThumbnailUrl = episode.ThumbnailUrl,
                ReleaseDate = episode.ReleaseDate
            };
        }
        private static void ValidateEpisode(
    int seasonNumber,
    int episodeNumber,
    string title,
    int? durationMinutes)
        {
            if (seasonNumber < 1)
                throw new InvalidOperationException(
                    "Mövsüm nömrəsi ən azı 1 olmalıdır.");

            if (episodeNumber < 1)
                throw new InvalidOperationException(
                    "Bölüm nömrəsi ən azı 1 olmalıdır.");

            if (string.IsNullOrWhiteSpace(title))
                throw new InvalidOperationException(
                    "Bölüm adı boş ola bilməz.");

            if (durationMinutes.HasValue && durationMinutes <= 0)
                throw new InvalidOperationException(
                    "Bölüm müddəti 0-dan böyük olmalıdır.");
        }
    }
}
