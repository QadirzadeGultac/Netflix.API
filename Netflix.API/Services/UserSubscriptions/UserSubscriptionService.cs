using Netflix.API.DTOs.UserSubscriptions;
using Netflix.API.Repositories.CardData;
using Netflix.API.Repositories.SubscriptionPlans;
using Netflix.API.Repositories.Users;
using Netflix.API.Repositories.UserSubscriptions;

namespace Netflix.API.Services.UserSubscriptions
{
    public class UserSubscriptionService
    {
        private readonly UserSubscriptionRepository _userSubscriptionRepository;
        private readonly SubscriptionPlanRepository _subscriptionPlanRepository;
        private readonly UserRepository _userRepository;
        private readonly CardDataRepository _cardDataRepository;

        public UserSubscriptionService(UserSubscriptionRepository userSubscriptionRepository,
            SubscriptionPlanRepository subscriptionPlanRepository,
            UserRepository userRepository, CardDataRepository cardDataRepository)
        {
            _userSubscriptionRepository = userSubscriptionRepository;
            _subscriptionPlanRepository = subscriptionPlanRepository;
            _userRepository = userRepository;
            _cardDataRepository = cardDataRepository;
        }


        public async Task<UserSubscriptionResponseDto> CreateAsync(string userId, CreateUserSubscriptionDto dto)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                throw new KeyNotFoundException("İstifadəçi tapılmadı.");
            }

            var plan = await _subscriptionPlanRepository.GetByIdAsync(dto.PlanId);
            if (plan == null)
            {
                throw new KeyNotFoundException("Bele bir plan yoxdu");
            }
            if (!plan.IsActive)
            {
                throw new InvalidOperationException("Bu plan aktiv deyil.");
            }


            var cardData = await _cardDataRepository.GetByIdAsync(dto.CardDataId);
            if (cardData == null || cardData.UserId != userId)
            {
                throw new KeyNotFoundException("İstifadəçinin kartı tapılmadı.");
            }

            var active = await _userSubscriptionRepository.GetActiveByUserIdAsync(userId);

            if (active != null)
            {
                throw new InvalidOperationException("İstifadəçinin artıq aktiv abunəliyi var.");
            }

            var now = DateTime.UtcNow;

            var userSubscriptions = new Models.UserSubscriptions
            {
                UserId = userId,
                PlanId = plan.Id,
                CardDataId = cardData.Id,
                Status = "Pending",
                StartDate = null,
                EndDate = null,
                AutoRenew = dto.AutoRenew,
                CanceledAt = null
            };

            await _userSubscriptionRepository.AddAsync(userSubscriptions);

            return MapToResponseDto(userSubscriptions, plan.Name);
        }

        public async Task<UserSubscriptionResponseDto> GetByIdAsync(
    string id,
    string userId)
        {
            var userSubscription = await _userSubscriptionRepository.GetByIdAsync(id);

            if (userSubscription == null)
            {
                throw new KeyNotFoundException("Abunəlik tapılmadı.");
            }

            if (userSubscription.UserId != userId)
            {
                throw new UnauthorizedAccessException(
                    "Bu abunəliyə giriş icazəniz yoxdur.");
            }

            return MapToResponseDto(userSubscription, userSubscription.Plan.Name);
        }

        public async Task<List<UserSubscriptionResponseDto>> GetByUserIdAsync(string userId)
        {
            var userSubscriptions =
                await _userSubscriptionRepository.GetByUserIdAsync(userId);

            return userSubscriptions
                .Select(us => MapToResponseDto(us, us.Plan.Name))
                .ToList();
        }

        public async Task<UserSubscriptionResponseDto> GetActiveByUserIdAsync(string userId)
        {
            var userSubscriptions = await _userSubscriptionRepository.GetActiveByUserIdAsync(userId);
            if (userSubscriptions == null)
            {
                throw new KeyNotFoundException("Aktiv abunəliyi tapılmadı.");
            }
            return MapToResponseDto(userSubscriptions, userSubscriptions.Plan.Name);
        }

        public async Task<UserSubscriptionResponseDto> UpdateAutoRenewAsync(
    string userId, string id, UpdateUserSubscriptionDto dto)
        {
            var userSubscriptions = await _userSubscriptionRepository.GetByIdAsync(id);

            if (userSubscriptions == null)
            {
                throw new KeyNotFoundException("Abunəlik tapılmadı.");
            }

            if (userSubscriptions.UserId != userId)
            {
                throw new UnauthorizedAccessException("Bu abunəliyə icazəniz yoxdur.");
            }

            if (userSubscriptions.Status != "Active")
            {
                throw new InvalidOperationException(
                    "Yalnız aktiv abunəliyin avtomatik yenilənməsi dəyişdirilə bilər.");
            }

            userSubscriptions.AutoRenew = dto.AutoRenew;

            await _userSubscriptionRepository.UpdateAsync(userSubscriptions);
            return MapToResponseDto(userSubscriptions, userSubscriptions.Plan.Name);
        }

        public async Task CancelAsync(string userId)
        {
            var userSubscriptions = await _userSubscriptionRepository.GetActiveByUserIdAsync(userId);

            if(userSubscriptions == null)
            {
                throw new KeyNotFoundException("Aktiv abunəlik planı tapılmadı.");
            }

            userSubscriptions.Status = "Canceled";
            userSubscriptions.CanceledAt = DateTime.UtcNow;
            userSubscriptions.AutoRenew = false;

            await _userSubscriptionRepository.UpdateAsync(userSubscriptions);
        }


        private static UserSubscriptionResponseDto MapToResponseDto(
    Models.UserSubscriptions userSubscriptions,
    string planName)
        {
            return new UserSubscriptionResponseDto
            {
               Id = userSubscriptions.Id,
               Status =  userSubscriptions.Status,
               StartDate = userSubscriptions.StartDate,
               EndDate = userSubscriptions.EndDate,
               AutoRenew = userSubscriptions.AutoRenew,
               UserId = userSubscriptions.UserId,
               PlanId = userSubscriptions.PlanId,
               PlanName = planName
            };
        }
    }
}
