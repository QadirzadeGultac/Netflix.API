using Microsoft.EntityFrameworkCore;
using Netflix.API.Data;

namespace Netflix.API.Repositories.Watchlist
{
    public class WatchlistRepository
    {
        private readonly ApplicationDbContext _context;
        public WatchlistRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Models.Watchlist?> GetByIdAsync(string id)
        {
            return await _context.Watchlists.Include(w => w.Content)
                .FirstOrDefaultAsync(w => w.Id == id);
        }
        public async Task<List<Models.Watchlist>> GetByProfileIdAsync(string profileId)
        {
            return await _context.Watchlists.Include(w => w.Content)
                .Where(w => w.ProfileId == profileId)
                .OrderByDescending(w => w.AddedAt)
                .ToListAsync();
        }

        public async Task AddAsync(Models.Watchlist watchlist)
        {
            await _context.Watchlists.AddAsync(watchlist);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Models.Watchlist watchlist)
        {
            _context.Watchlists.Remove(watchlist);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(string profileId, string contentId)
        {
            return await _context.Watchlists.AnyAsync(w =>
                w.ProfileId == profileId &&
                w.ContentId == contentId);
        }
    }
}
