using Netflix.API.DTOs.Profiles;
using Netflix.API.Models;
using Netflix.API.Repositories.Profiles;
using Netflix.API.Repositories.Users;
using ProfileEntity = Netflix.API.Models.Profiles;
namespace Netflix.API.Services.Profiles
{
    public class ProfileService
    {
        private readonly ProfileRepository _profileRepository;
        private readonly UserRepository _userRepository;

        public ProfileService(ProfileRepository profileRepository, UserRepository userRepository)
        {
            _profileRepository = profileRepository;
            _userRepository = userRepository;
        }

        public async Task<ProfileResponseDto> CreateAsync(
            string userId, CreateProfileDto dto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            
            if(user == null)
            {
                throw new KeyNotFoundException("İstifadəçi tapılmadı.");
            }

            var profiles = await _profileRepository.GetByUserIdAsync(userId);

            if(profiles.Count >=5)
            {
                throw new InvalidOperationException("Bir istifadəçi maksimum 5 profil yarada bilər.");
            }
            var profileName = dto.Name.Trim();

            if (profiles.Any(p => p.Name.Equals(profileName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Bu adda profil artıq mövcuddur.");
            }
            var profile = new ProfileEntity
            {
                UserId = userId,
                Name = dto.Name.Trim(),
                IsKids = dto.IsKids,
                AvatarUrl = dto.AvatarUrl,
                PinCode = dto.PinCode,
                CreatedAt = DateTime.UtcNow
            };
            await _profileRepository.AddAsync(profile);

            return MapToResponseDto(profile);
        }


        public async Task<List<ProfileResponseDto>> GetByUserIdAsync(string userId)
        {
            var profiles = await _profileRepository.GetByUserIdAsync(userId);

            return profiles.Select(MapToResponseDto).ToList();
        }

        public async Task<ProfileResponseDto> GetByIdAsync(string id, string userId)
        {
            var profiles = await _profileRepository.GetByIdAsync(id);
           
            if(profiles == null || profiles.UserId != userId)
            {
                throw new KeyNotFoundException("Profil tapılmadı.");
            }
            return MapToResponseDto(profiles);
        }

        public async Task<ProfileResponseDto> UpdateAsync(
    string id, string userId, UpdateProfileDto dto)
        {
            var profile = await _profileRepository.GetByIdAsync(id);

            if (profile == null || profile.UserId != userId)
            {
                throw new KeyNotFoundException("Profil tapılmadı.");
            }

            var profileName = dto.Name.Trim();

            var profiles = await _profileRepository.GetByUserIdAsync(userId);

            if (profiles.Any(p =>
                p.Id != id &&
                p.Name.Equals(profileName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Bu adda profil artıq mövcuddur.");
            }

            profile.Name = profileName;
            profile.IsKids = dto.IsKids;
            profile.AvatarUrl = dto.AvatarUrl;
            profile.PinCode = dto.PinCode;

            await _profileRepository.UpdateAsync(profile);

            return MapToResponseDto(profile);
        }

        public async Task DeleteAsync(string id, string userId)
        {
            var profile = await _profileRepository.GetByIdAsync(id);

            if( profile == null || profile.UserId != userId)
            {
                throw new KeyNotFoundException("Profil tapılmadı.");
            }
            await _profileRepository.DeleteAsync(profile);
        }

        private static ProfileResponseDto MapToResponseDto(ProfileEntity profile)
        {
            return new ProfileResponseDto
            {
                Id = profile.Id,
                UserId = profile.UserId,
                Name = profile.Name,
                IsKids = profile.IsKids,
                AvatarUrl = profile.AvatarUrl,
                CreatedAt = profile.CreatedAt
            };
        }

    }
}
