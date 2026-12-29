using Microsoft.EntityFrameworkCore;
using Netflix.API.Data;

namespace Netflix.API.Repositories.CardData
{
    public class CardDataRepository
    {
        private readonly ApplicationDbContext _context;

        public CardDataRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Models.CardData?> GetByIdAsync(string id)
        {
            return await _context.CardData.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Models.CardData>> GetByUserIdAsync(string userId)
        {
            return await _context.CardData.Where(x => x.UserId == userId).ToListAsync();
        }
        public async Task AddAsync(Models.CardData card)
        {
            await _context.CardData.AddAsync(card);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(Models.CardData card)
        {
            _context.CardData.Remove(card);
            await _context.SaveChangesAsync();
        }
    }
}
