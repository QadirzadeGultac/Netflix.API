using Microsoft.EntityFrameworkCore;
using Netflix.API.Data;

namespace Netflix.API.Repositories.Contents
{
    public class ContentRepository
    {
        private readonly ApplicationDbContext _context;

        public ContentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Models.Contents?> GetByIdAsync(string id)
        {
            return await _context.Contents.Include(c => c.ContentGenres)
                .ThenInclude(cg => cg.Genre)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Models.Contents>> GetAllAsync()
        {
            return await _context.Contents.Include(c => c.ContentGenres)
                .ThenInclude(cg => cg.Genre)
                .ToListAsync();
        }

        public async Task AddAsync(Models.Contents content)
        {
            await _context.Contents.AddAsync(content);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Models.Contents content)
        {
            _context.Contents.Update(content);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(Models.Contents content)
        {
            _context.Contents.Remove(content);
            await _context.SaveChangesAsync();
        }
    }
}
