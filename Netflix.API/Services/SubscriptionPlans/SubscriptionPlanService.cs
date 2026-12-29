
using Netflix.API.DTOs.SubscriptionPlans;
using Netflix.API.Repositories.SubscriptionPlans;

namespace Netflix.API.Services.SubscriptionPlans
{
    public class SubscriptionPlanService
    {
        private readonly SubscriptionPlanRepository _planRepository;

        public SubscriptionPlanService(
            SubscriptionPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public async Task<SubscriptionPlanResponseDto> CreateAsync(
            CreateSubscriptionPlanDto dto)
        {
            ValidatePlan(dto.Name, dto.Price, dto.BillingCycle,
                dto.MaxProfiles, dto.MaxStreams, dto.MaxQuality);

            var plans = await _planRepository.GetAllAsync();
            var planName = dto.Name.Trim();

            if (plans.Any(p =>
                p.Name.Equals(planName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    "Bu adda abunəlik planı artıq mövcuddur.");
            }

            var plan = new Models.SubscriptionPlans
            {
                Name = planName,
                Price = dto.Price,
                BillingCycle = dto.BillingCycle.Trim(),
                MaxProfiles = dto.MaxProfiles,
                MaxStreams = dto.MaxStreams,
                MaxQuality = dto.MaxQuality.Trim(),
                IsActive = dto.IsActive
            };

            await _planRepository.AddAsync(plan);

            return MapToResponseDto(plan);
        }

        public async Task<List<SubscriptionPlanResponseDto>> GetAllAsync()
        {
            var plans = await _planRepository.GetAllAsync();

            return plans.Select(MapToResponseDto).ToList();
        }

        public async Task<SubscriptionPlanResponseDto> GetByIdAsync(string id)
        {
            var plan = await _planRepository.GetByIdAsync(id);

            if (plan == null)
            {
                throw new KeyNotFoundException(
                    "Abunəlik planı tapılmadı.");
            }

            return MapToResponseDto(plan);
        }

        public async Task<SubscriptionPlanResponseDto> UpdateAsync(
            string id, UpdateSubscriptionPlanDto dto)
        {
            var plan = await _planRepository.GetByIdAsync(id);

            if (plan == null)
            {
                throw new KeyNotFoundException(
                    "Abunəlik planı tapılmadı.");
            }

            ValidatePlan(dto.Name, dto.Price, dto.BillingCycle,
                dto.MaxProfiles, dto.MaxStreams, dto.MaxQuality);

            var plans = await _planRepository.GetAllAsync();
            var planName = dto.Name.Trim();

            if (plans.Any(p =>
                p.Id != id &&
                p.Name.Equals(planName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    "Bu adda başqa abunəlik planı mövcuddur.");
            }

            plan.Name = planName;
            plan.Price = dto.Price;
            plan.BillingCycle = dto.BillingCycle.Trim();
            plan.MaxProfiles = dto.MaxProfiles;
            plan.MaxStreams = dto.MaxStreams;
            plan.MaxQuality = dto.MaxQuality.Trim();
            plan.IsActive = dto.IsActive;

            await _planRepository.UpdateAsync(plan);

            return MapToResponseDto(plan);
        }

        public async Task DeleteAsync(string id)
        {
            var plan = await _planRepository.GetByIdAsync(id);

            if (plan == null)
            {
                throw new KeyNotFoundException(
                    "Abunəlik planı tapılmadı.");
            }

            if (plan.UserSubscriptions.Any())
            {
                throw new InvalidOperationException(
                    "Bu plan istifadəçilərin abunəliklərində istifadə olunur və silinə bilməz.");
            }

            await _planRepository.DeleteAsync(plan);
        }

        private static void ValidatePlan(
            string name,
            decimal price,
            string billingCycle,
            int maxProfiles,
            int maxStreams,
            string maxQuality)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidOperationException("Plan adı boş ola bilməz.");

            if (price <= 0)
                throw new InvalidOperationException("Planın qiyməti 0-dan böyük olmalıdır.");

            if (string.IsNullOrWhiteSpace(billingCycle) ||
                !(billingCycle.Trim().Equals("Monthly", StringComparison.OrdinalIgnoreCase) ||
                  billingCycle.Trim().Equals("Yearly", StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    "BillingCycle yalnız Monthly və ya Yearly ola bilər.");
            }

            if (maxProfiles < 1)
                throw new InvalidOperationException("Profil sayı ən azı 1 olmalıdır.");

            if (maxStreams < 1)
                throw new InvalidOperationException("Yayım sayı ən azı 1 olmalıdır.");

            if (string.IsNullOrWhiteSpace(maxQuality))
                throw new InvalidOperationException("Maksimum görüntü keyfiyyəti boş ola bilməz.");
        }

        private static SubscriptionPlanResponseDto MapToResponseDto(
            Models.SubscriptionPlans plan)
        {
            return new SubscriptionPlanResponseDto
            {
                Id = plan.Id,
                Name = plan.Name,
                Price = plan.Price,
                BillingCycle = plan.BillingCycle,
                MaxProfiles = plan.MaxProfiles,
                MaxStreams = plan.MaxStreams,
                MaxQuality = plan.MaxQuality,
                IsActive = plan.IsActive
            };
        }
    }
}
