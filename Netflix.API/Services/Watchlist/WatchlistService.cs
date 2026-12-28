using Netflix.API.DTOs.Watchlist;
using Netflix.API.Repositories.Contents;
using Netflix.API.Repositories.Profiles;
using Netflix.API.Repositories.Watchlist;

namespace Netflix.API.Services.Watchlist
{
    public class WatchlistService
    {
        private readonly WatchlistRepository _watchlistRepository;
        private readonly ProfileRepository _profileRepository;
        private readonly ContentRepository _contentRepository;
        public WatchlistService(WatchlistRepository watchlistRepository, ProfileRepository profileRepository, ContentRepository contentRepository)
        {
            _watchlistRepository = watchlistRepository;
            _profileRepository = profileRepository;
            _contentRepository = contentRepository;
        }

        public async Task<List<WatchlistResponseDto>?> GetByProfileIdAsync(string profileId, string userId)
        {
            var profile = await _profileRepository.GetByIdAsync(profileId);

            if (profile == null || profile.UserId != userId)
            {
                return null;
            }

            var watchlists = await _watchlistRepository.GetByProfileIdAsync(profileId);

            return watchlists.Select(w => new WatchlistResponseDto
            {
                Id = w.Id,
                ProfileId = w.ProfileId,
                ContentId = w.ContentId,
                ContentName = w.Content.Name,
                ThumbnailUrl = w.Content.ThumbnailUrl ?? string.Empty,
                AddedAt = w.AddedAt
            }).ToList();
        }

        public async Task<bool> AddAsync(AddToWatchlistDto dto, string userId)
        {
            var profile = await _profileRepository.GetByIdAsync(dto.ProfileId);

            if(profile == null || profile.UserId != userId)
            {
                return false;
            }

            var content = await _contentRepository.GetByIdAsync(dto.ContentId);

            if(content == null)
            {
                return false;
            }
            var exists = await _watchlistRepository.ExistsAsync(dto.ProfileId, dto.ContentId);
            if(exists)
            {
                return false;
            }

            var watchlist = new Models.Watchlist
            {
                ProfileId = dto.ProfileId,
                ContentId = dto.ContentId,
            };
            await _watchlistRepository.AddAsync(watchlist);
            return true;
        }

        public async Task<bool> DeleteAsync(string id, string userId)
        {
            var watchlist = await _watchlistRepository.GetByIdAsync(id);

            if(watchlist == null)
            {
                return false;
            }
            var profile = await _profileRepository.GetByIdAsync(watchlist.ProfileId);

            if(profile == null || profile.UserId != userId)
            {
                return false;
            }
            await _watchlistRepository.DeleteAsync(watchlist);
            return true;

        }
    }
}
