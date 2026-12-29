using Netflix.API.DTOs.CardData;
using Netflix.API.Repositories.CardData;

namespace Netflix.API.Services.CardData
{
    public class CardDataService
    {
        private readonly CardDataRepository _cardDataRepository;
        public CardDataService(CardDataRepository cardDataRepository)
        {
            _cardDataRepository = cardDataRepository;
        }
        public async Task<CardDataResponseDto?> GetByIdAsync(string id, string userId)
        {
            var card = await _cardDataRepository.GetByIdAsync(id);
            if(card == null || card.UserId != userId)
            {
                return null;
            }
            return MapToDto(card);
        }
        public async Task<List<CardDataResponseDto>> GetByUserIdAsync(string userId)
        {
            var cards = await _cardDataRepository.GetByUserIdAsync(userId);
            return cards.Select(MapToDto).ToList();
        }

        public async Task CreateAsync(CreateCardDataDto dto, string userId)
        {
            var card = new Models.CardData
            {
                UserId = userId,
                CardToken = dto.CardToken,
                LastFourDigits = dto.LastFourDigits,
                CardBrand = dto.CardBrand,
                ExpMonth = dto.ExpMonth,
                ExpYear = dto.ExpYear
            };

            await _cardDataRepository.AddAsync(card);
        }
        public async Task<bool> DeleteAsync(string id, string userId)
        {
            var card = await _cardDataRepository.GetByIdAsync(id);
            if( card == null || card.UserId != userId)
            {
                return false;
            }
            await _cardDataRepository.DeleteAsync(card);
            return true;
        }

        private static CardDataResponseDto MapToDto(Models.CardData card)
        {
            return new CardDataResponseDto
            {
                Id = card.Id,
                LastFourDigits = card.LastFourDigits,
                CardBrand = card.CardBrand,
                ExpMonth = card.ExpMonth,
                ExpYear = card.ExpYear
            };
        }
    }
}
