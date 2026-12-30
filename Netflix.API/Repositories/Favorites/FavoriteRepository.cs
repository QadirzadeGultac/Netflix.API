using Microsoft.EntityFrameworkCore;
using Netflix.API.Data;

namespace Netflix.API.Repositories.Favorites
{
    public class FavoriteRepository
    {
        private readonly ApplicationDbContext _context;
        public FavoriteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Models.Favorite favorite)
        {
            await _context.Favorite.AddAsync(favorite);
            await _context.SaveChangesAsync();
        }

        public async Task<Models.Favorite?> GetByIdAsync(string id)
        {
            return await _context.Favorite.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Models.Favorite>> GetByProfileIdAsync(string profileId)
        {
            return await _context.Favorite.Include(f => f.Content)
                .Where(f => f.ProfileId == profileId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(string profileId, string contentId)
        {
            return await _context.Favorite.AnyAsync(f => f.ProfileId == profileId && f.ContentId == contentId);
        }

        public async Task DeleteAsync(Models.Favorite favorite)
        {
            _context.Favorite.Remove(favorite);
            await _context.SaveChangesAsync();
        }
    }
}
