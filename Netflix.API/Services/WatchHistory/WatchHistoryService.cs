using Netflix.API.DTOs.WatchHistory;
using Netflix.API.Repositories.Contents;
using Netflix.API.Repositories.Episodes;
using Netflix.API.Repositories.Profiles;
using Netflix.API.Repositories.WatchHistory;

namespace Netflix.API.Services.WatchHistory
{
    public class WatchHistoryService
    {
        private readonly WatchHistoryRepository _watchHistoryRepository;
        private readonly ProfileRepository _profileRepository;
        private readonly ContentRepository _contentRepository;
        private readonly EpisodeRepository _episodeRepository;

        public WatchHistoryService(WatchHistoryRepository watchHistoryRepository, ProfileRepository profileRepository, ContentRepository contentRepository, EpisodeRepository episodeRepository)
        {
            _watchHistoryRepository = watchHistoryRepository;
            _profileRepository = profileRepository;
            _contentRepository = contentRepository;
            _episodeRepository = episodeRepository;
        }
        public async Task<List<WatchHistoryResponseDto>?> GetByProfileIdAsync(string profileId, string userId)
        {
            var profile = await _profileRepository.GetByIdAsync(profileId);
            if (profile == null || profile.UserId != userId)
            {
                return null;
            }

            var histories = await _watchHistoryRepository.GetByProfileIdAsync(profileId);
            return histories.Select(MapToDto).ToList();
        }

        public async Task<bool> CreateAsync(CreateWatchHistoryDto dto, string userId)
        {
            var profile = await _profileRepository.GetByIdAsync(dto.ProfileId);

            if (profile == null || profile.UserId != userId)
            {
                return false;
            }
            var content = await _contentRepository.GetByIdAsync(dto.ContentId);

            if(content == null)
            {
                return false;
            }
            if (!string.IsNullOrEmpty(dto.EpisodeId))
            {
                var episode = await _episodeRepository.GetByIdAsync(dto.EpisodeId);
                if(episode == null || episode.ContentId != dto.ContentId)
                {
                    return false;
                }
            }
            var watchHistory = new Models.WatchHistory
            {
                ProfileId = dto.ProfileId,
                ContentId = dto.ContentId,
                EpisodeId = dto.EpisodeId,
                WatchedDurationSeconds = dto.WatchedDurationSeconds,
                IsCompleted = dto.IsCompleted,
                LastWatchedAt = DateTime.UtcNow
            };

            await _watchHistoryRepository.AddAsync(watchHistory);
            return true;
        }

        public async Task<bool> DeleteAsync(string id, string userId)
        {
            var history = await _watchHistoryRepository.GetByIdAsync(id);
            if(history == null)
            {
                return false;
            }
            var profile = await _profileRepository.GetByIdAsync(history.ProfileId);

            if (profile == null || profile.UserId != userId)
            {
                return false;
            }
            await _watchHistoryRepository.DeleteAsync(history);
            return true;
        }

        private static WatchHistoryResponseDto MapToDto(Models.WatchHistory history)
        {
            return new WatchHistoryResponseDto
            {
                Id = history.Id,
                ProfileId = history.ProfileId,
                ContentId = history.ContentId,
                ContentName = history.Content.Name,
                EpisodeId = history.EpisodeId,
                EpisodeName = history.Episode?.Title,
                WatchedDurationSeconds = history.WatchedDurationSeconds,
                IsCompleted = history.IsCompleted,
                LastWatchedAt = history.LastWatchedAt
            };
        }
    }
}
