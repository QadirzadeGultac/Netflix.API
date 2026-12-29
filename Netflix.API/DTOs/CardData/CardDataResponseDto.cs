namespace Netflix.API.DTOs.CardData
{
    public class CardDataResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string LastFourDigits { get; set; } = string.Empty;
        public string CardBrand { get; set; } = string.Empty;
        public int ExpMonth { get; set; }
        public int ExpYear { get; set; }
    }
}