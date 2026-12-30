using Netflix.API.DTOs.Favorites;
using Netflix.API.Repositories.Contents;
using Netflix.API.Repositories.Favorites;
using Netflix.API.Repositories.Profiles;

namespace Netflix.API.Services.Favorites
{
    public class FavoriteService
    {
        private readonly FavoriteRepository _favoriteRepository;
        private readonly ProfileRepository _profileRepository;
        private readonly ContentRepository _contentRepository;

        public FavoriteService(FavoriteRepository favoriteRepository, 
            ProfileRepository profileRepository, ContentRepository contentRepository)
        {
            _favoriteRepository = favoriteRepository;
            _profileRepository = profileRepository;
            _contentRepository = contentRepository;
        }

        public async Task<FavoriteResponseDto> CreateAsync(CreateFavoriteDto dto, string userId)
        {
            var profile = await _profileRepository.GetByIdAsync(dto.ProfileId);
            if(profile == null || profile.UserId != userId)
            {
                throw new InvalidOperationException("Profil tapılmadı.");
            }

            var content = await _contentRepository.GetByIdAsync(dto.ContentId);

            if(content == null)
            {
                throw new InvalidOperationException("Kontent tapılmadı.");
            }

            var exists = await _favoriteRepository.ExistsAsync(dto.ProfileId, dto.ContentId);
            if (exists)
            {
                throw new InvalidOperationException("Bu kontent artıq Favorite siyahısındadır.");
            }

            var favorite = new Models.Favorite
            {
                ProfileId = dto.ProfileId,
                ContentId = dto.ContentId
            };

            await _favoriteRepository.AddAsync(favorite);
            return MapToDto(favorite, content.Name, content.ThumbnailUrl);
        }

        public async Task<List<FavoriteResponseDto>> GetByProfileIdAsync(string profileId,
            string userId)
        {
            var profile = await _profileRepository.GetByIdAsync(profileId);
            if(profile == null || profile.UserId != userId)
            {
                throw new InvalidOperationException("Profil tapılmadı.");
            }

            var favorites = await _favoriteRepository.GetByProfileIdAsync(profileId);

            return favorites.Select(f => MapToDto(
                f, f.Content.Name, f.Content.ThumbnailUrl)).ToList();
        }
        public async Task<bool> DeleteAsync(string id, string userId)
        {
            var favorite = await _favoriteRepository.GetByIdAsync(id);

            if(favorite == null)
            {
                return false;
            }
                

            var profile = await _profileRepository.GetByIdAsync(favorite.ProfileId);
            if(profile == null || profile.UserId != userId)
            {
                throw new InvalidOperationException("Bu əməliyyata icazəniz yoxdur.");
            }

            await _favoriteRepository.DeleteAsync(favorite);
            return true;
        }

        private static FavoriteResponseDto MapToDto(
            Models.Favorite favorite,
            string contentName,
            string thumbnailUrl)
        {
            return new FavoriteResponseDto
            {
                Id = favorite.Id,
                ProfileId = favorite.ProfileId,
                ContentId = favorite.ContentId,
                ContentName = contentName,
                ThumbnailUrl = thumbnailUrl,
                CreatedAt = favorite.CreatedAt
            };
        }
    }
}
