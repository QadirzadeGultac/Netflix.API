using Microsoft.EntityFrameworkCore;
using Netflix.API.Data;

namespace Netflix.API.Repositories.Episodes
{
    public class EpisodeRepository
    {
        private readonly ApplicationDbContext _context;
        public EpisodeRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Models.Episode?> GetByIdAsync(string id)
        {
            return await _context.Episodes.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<List<Models.Episode>> GetByContentIdAsync(string contentId)
        {
            return await _context.Episodes.Where(e => e.ContentId == contentId)
                .OrderBy(e => e.SeasonNumber).ThenBy(e => e.EpisodeNumber).ToListAsync();
        }

        public async Task AddAsync(Models.Episode episode)
        {
            await _context.Episodes.AddAsync(episode);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Models.Episode episode)
        {
            _context.Episodes.Update(episode);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(Models.Episode episode)
        {
            _context.Episodes.Remove(episode);
            await _context.SaveChangesAsync();
        }
    }
}
