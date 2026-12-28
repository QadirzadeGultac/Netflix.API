using Netflix.API.DTOs.Payments;
using Netflix.API.Repositories.CardData;
using Netflix.API.Repositories.Payments;
using Netflix.API.Repositories.UserSubscriptions;
using System.Linq;

namespace Netflix.API.Services.Payments
{
    public class PaymentService
    {
        private readonly PaymentRepository _paymentRepository;
        private readonly UserSubscriptionRepository _userSubscriptionRepository;
        private readonly CardDataRepository _cardDataRepository;

        public PaymentService(PaymentRepository paymentRepository, UserSubscriptionRepository userSubscriptionRepository, CardDataRepository cardDataRepository)
        {
            _paymentRepository = paymentRepository;
            _userSubscriptionRepository = userSubscriptionRepository;
            _cardDataRepository = cardDataRepository;
        }

        public async Task<PaymentResponseDto> CreateAsync(string userId, CreatePaymentDto dto)
        {
            var subscription = await _userSubscriptionRepository.GetByIdAsync(dto.UserSubscriptionId);

            if(subscription == null)
            {
                throw new KeyNotFoundException("Abunəlik tapılmadı.");
            }
            if (subscription.UserId != userId)
            {
                throw new UnauthorizedAccessException("Bu abunəliyə icazəniz yoxdur.");
            }
            if(subscription.Status != "Pending")
            {
                throw new InvalidOperationException(
            "Yalnız Pending statuslu abunəlik üçün ödəniş yaradıla bilər.");
            }

            var card = await _cardDataRepository.GetByIdAsync(dto.CardDataId);

            if(card == null || card.UserId != userId)
            {
                throw new KeyNotFoundException("Kart tapılmadı.");
            }

            if(subscription.CardDataId != card.Id)
            {
                throw new InvalidOperationException(
           "Seçilmiş kart abunəlikdə qeyd olunan kartla uyğun deyil.");
            }

            var payment = new Models.Payments
            {
                UserSubscriptionId = subscription.Id,
                CardDataId = card.Id,
                Amount = subscription.Plan.Price,
                Currency = "AZN",
                Status = "Pending",
                ProviderTransactionId = string.Empty,
                PaidAt = null
            };

            await _paymentRepository.AddAsync(payment);

            return new PaymentResponseDto
            {
                Id = payment.Id,
                UserSubscriptionId = payment.UserSubscriptionId,
                Amount = payment.Amount,
                Currency = payment.Currency,
                Status = payment.Status,
                ProviderTransactionId = payment.ProviderTransactionId,
                PaidAt = payment.PaidAt
            };
        }

        public async Task<PaymentResponseDto> GetByIdAsync(string id, string userId)
        {
            var payment = await _paymentRepository.GetByIdAsync(id);
            if(payment == null)
            {
                throw new KeyNotFoundException("Ödəniş tapılmadı");
            }
            var subscription = await _userSubscriptionRepository.GetByIdAsync(payment.UserSubscriptionId);

            if (subscription == null || subscription.UserId != userId)
            {
                throw new UnauthorizedAccessException("Bu ödənişə giriş icazəniz yoxdur.");
            }
            return new PaymentResponseDto
            {
                Id = payment.Id,
                UserSubscriptionId = payment.UserSubscriptionId,
                Amount = payment.Amount,
                Currency = payment.Currency,
                Status = payment.Status,
                ProviderTransactionId = payment.ProviderTransactionId,
                PaidAt = payment.PaidAt
            };
        }

        public async Task<List<PaymentResponseDto>> GetByUserSubscriptionIdAsync(string subscriptionId, string userId)
        {

            var subscription = await _userSubscriptionRepository.GetByIdAsync(subscriptionId);

            if (subscription == null)
            {
                throw new KeyNotFoundException("Abunəlik tapılmadı.");
            }

            if (subscription.UserId != userId)
            {
                throw new UnauthorizedAccessException("Bu abunəliyə giriş icazəniz yoxdur.");
            }

            var payments = await _paymentRepository.GetByUserSubscriptionIdAsync(subscriptionId);

            if (payments.Count == 0)
            {
                throw new KeyNotFoundException("Bu abunəliyə aid ödəniş tapılmadı.");
            }
            return payments.Select(payment => new PaymentResponseDto
            {
                Id = payment.Id,
                UserSubscriptionId = payment.UserSubscriptionId,
                Amount = payment.Amount,
                Currency = payment.Currency,
                Status = payment.Status,
                ProviderTransactionId = payment.ProviderTransactionId,
                PaidAt = payment.PaidAt
            }).ToList();
        }

        public async Task<PaymentResponseDto> ConfirmPaymentAsync(string id)
        {
            var payment = await _paymentRepository.GetByIdAsync(id);
            if (payment == null)
            {
                throw new KeyNotFoundException("Ödəniş tapılmadı");
            }
            if (payment.Status != "Pending")
            {
                throw new InvalidOperationException("Ödəniş tələb olunmur.");
            }
            var subscription = await _userSubscriptionRepository.GetByIdAsync(payment.UserSubscriptionId);
            if (subscription == null)
            {
                throw new KeyNotFoundException("Abunəlik tapılmadı.");
            }
            if(subscription.Status != "Pending")
            {
                throw new InvalidOperationException("Abunəlik aktiv deyil.");
            }
            var now = DateTime.UtcNow;
            subscription.StartDate = now;
            if(subscription.Plan.BillingCycle == "Monthly")
            {
                subscription.EndDate = subscription .StartDate.AddMonths(1);
            }
            else if(subscription.Plan.BillingCycle == "Yearly")
            {
                subscription.EndDate = subscription.StartDate.AddYears(1);
            }
            else
            {
                throw new InvalidOperationException("BillingCycle dəyəri düzgün deyil.");
            }
            payment.Status = "Succeeded";
            payment.PaidAt = now;
            subscription.Status = "Active";

            await _paymentRepository.UpdateAsync(payment);
            await _userSubscriptionRepository.UpdateAsync(subscription);
            return new PaymentResponseDto
            {
                Id = payment.Id,
                UserSubscriptionId = payment.UserSubscriptionId,
                Amount = payment.Amount,
                Currency = payment.Currency,
                Status = payment.Status,
                ProviderTransactionId = payment.ProviderTransactionId,
                PaidAt = payment.PaidAt
            };
        }
    }
}
