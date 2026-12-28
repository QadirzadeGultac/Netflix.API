using Microsoft.EntityFrameworkCore;
using Netflix.API.Data;

namespace Netflix.API.Repositories.WatchHistory
{
    public class WatchHistoryRepository
    {
        private readonly ApplicationDbContext _context;
        public WatchHistoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Models.WatchHistory?> GetByIdAsync(string id)
        {
            return await _context.WatchHistories.Include(h => h.Content)
                .Include(h => h.Episode).FirstOrDefaultAsync(h => h.Id == id);
        }
        public async Task<List<Models.WatchHistory>> GetByProfileIdAsync(string prfofileId)
        {
            return await _context.WatchHistories.Include(h => h.Content)
                .Include(h => h.Episode).Where(h => h.ProfileId == prfofileId).OrderByDescending(h => h.LastWatchedAt)
                .ToListAsync();
        }
        public async Task AddAsync(Models.WatchHistory watchHistory)
        {
            await _context.WatchHistories.AddAsync(watchHistory);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Models.WatchHistory watchHistory)
        {
            _context.WatchHistories.Update(watchHistory);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(Models.WatchHistory watchHistory)
        {
            _context.WatchHistories.Remove(watchHistory);
            await _context.SaveChangesAsync();
        }
    }
}
