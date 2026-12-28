using System.ComponentModel.DataAnnotations;

namespace Netflix.API.DTOs.Payments
{
    public class CreatePaymentDto
    {
        [Required]
        public string UserSubscriptionId { get; set; } = string.Empty;

        [Required]
        public string CardDataId { get; set; } = string.Empty;
    }
}
