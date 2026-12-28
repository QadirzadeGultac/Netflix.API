using Microsoft.EntityFrameworkCore;
using Netflix.API.Data;

namespace Netflix.API.Repositories.ContentGenres
{
    public class ContentGenreRepository
    {
        private readonly ApplicationDbContext _context;
        public ContentGenreRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Models.ContentGenres?> GetByIdAsync(string id)
        {
            return await _context.ContentGenres.Include(x => x.Content).Include(
                x => x.Genre).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Models.ContentGenres>> GetByContentIdAsync(string contentId)
        {
            return await _context.ContentGenres.Include(x => x.Content)
                .Include(x => x.Genre)
                .Where(x => x.ContentId == contentId).ToListAsync();
        }

        public async Task AddAsync(Models.ContentGenres contentGenres)
        {
            await _context.ContentGenres.AddAsync(contentGenres);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Models.ContentGenres>> GetAllAsync()
        {
            return await _context.ContentGenres
                .Include(x => x.Content)
                .Include(x => x.Genre)
                .ToListAsync();
        }

        public async Task DeleteAsync(Models.ContentGenres contentGenres)
        {
            _context.ContentGenres.Remove(contentGenres);
            await _context.SaveChangesAsync();
        }
    }
}
