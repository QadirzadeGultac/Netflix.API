
using Microsoft.AspNetCore.Identity;
using UserEntity = Netflix.API.Models.Users;
using Netflix.API.Repositories.Users;
using Netflix.API.Repositories.RefreshTokens;
using Netflix.API.DTOs.Users;
using Netflix.API.Services.Jwt;

namespace Netflix.API.Services.Users
{
    public class UserService
    {
        private readonly UserRepository _userRepository;
        private readonly RefreshTokenRepository _refreshTokenRepository;
        private readonly JwtService _jwtService;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<UserEntity> _passwordHasher;

        public UserService(
            UserRepository userRepository,
            RefreshTokenRepository refreshTokenRepository,
            JwtService jwtService,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _jwtService = jwtService;
            _configuration = configuration;

            _passwordHasher = new PasswordHasher<UserEntity>();
        }

        public async Task<UserResponseDto> RegisterAsync(RegisterUserDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            var existingUser = await _userRepository.GetByEmailAsync(email);

            if (existingUser != null)
            {
                throw new InvalidOperationException(
                    "Bu email artıq qeydiyyatdan keçib.");
            }

            var user = new UserEntity
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = email,
                Role = "User",
                DateOfBirth = dto.DateOfBirth,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                dto.Password
            );

            await _userRepository.AddAsync(user);

            return new UserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                DateOfBirth = user.DateOfBirth,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
            };
        }

        public async Task<LoginResponseDto> LoginAsync(LoginUserDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null)
            {
                throw new UnauthorizedAccessException(
                    "Email və ya şifrə yanlışdır.");
            }

            if (!user.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "Hesab aktiv deyil!");
            }

            var passwordResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                dto.Password
            );

            if (passwordResult == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException(
                    "Email və ya şifrə yanlışdır.");
            }

            if (passwordResult == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _passwordHasher.HashPassword(
                    user,
                    dto.Password
                );

                user.UpdatedAt = DateTime.UtcNow;

                await _userRepository.UpdateAsync(user);
            }

            // Access Token yarat
            var accessToken = _jwtService.GenerateToken(user);

            // Refresh Token yarat
            var refreshToken = _jwtService.GenerateRefreshToken();

            // Refresh Token-in hash-ini hesabla
            var refreshTokenHash = _jwtService.HashRefreshToken(refreshToken);

            var refreshTokenDays = double.Parse(
                _configuration["Jwt:RefreshTokenExpiresInDays"]!
            );

            // Refresh Token məlumatlarını bazaya yaz
            var refreshTokenEntity = new Netflix.API.Models.RefreshTokens
            {
                UserId = user.Id,
                TokenHash = refreshTokenHash,
                ExpiresAt = DateTime.UtcNow.AddDays(refreshTokenDays),
                CreatedAt = DateTime.UtcNow
            };

            await _refreshTokenRepository.AddAsync(refreshTokenEntity);

            // Hər iki tokeni istifadəçiyə qaytar
            return new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }


        public async Task<TokenResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto)
        {
            // 1. Göndərilən tokenin hash-ini hesabla
            var tokenHash = _jwtService.HashRefreshToken(dto.RefreshToken);

            // 2. Tokeni database-də tap
            var storedToken = await _refreshTokenRepository
                .GetByTokenHashAsync(tokenHash);

            // 3. Tokenin etibarlılığını yoxla
            if (storedToken == null ||
                storedToken.RevokedAt != null ||
                storedToken.ExpiresAt <= DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException(
                    "Refresh Token etibarsızdır və ya vaxtı bitib.");
            }

            // 4. İstifadəçini tap
            var user = await _userRepository.GetByIdAsync(storedToken.UserId);

            if (user == null || !user.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "İstifadəçi tapılmadı və ya hesab aktiv deyil.");
            }

            // 5. Köhnə tokeni ləğv et
            storedToken.RevokedAt = DateTime.UtcNow;

            await _refreshTokenRepository.UpdateAsync(storedToken);

            // 6. Yeni tokenlər yarat
            var accessToken = _jwtService.GenerateToken(user);

            var refreshToken = _jwtService.GenerateRefreshToken();

            var newTokenHash = _jwtService.HashRefreshToken(refreshToken);

            var refreshTokenDays = double.Parse(
                _configuration["Jwt:RefreshTokenExpiresInDays"]!
            );

            // 7. Yeni Refresh Token-i database-ə yaz
            var newRefreshToken = new Netflix.API.Models.RefreshTokens
            {
                UserId = user.Id,
                TokenHash = newTokenHash,
                ExpiresAt = DateTime.UtcNow.AddDays(refreshTokenDays),
                CreatedAt = DateTime.UtcNow
            };

            await _refreshTokenRepository.AddAsync(newRefreshToken);

            // 8. Yeni tokenləri qaytar
            return new TokenResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

    }
}
