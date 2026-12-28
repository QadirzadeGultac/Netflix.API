using Microsoft.EntityFrameworkCore;
using Netflix.API.Data;

namespace Netflix.API.Repositories.Profiles
{
    public class ProfileRepository
    {
        private readonly ApplicationDbContext _context;

        public ProfileRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Models.Profiles?> GetByIdAsync(string id)
        {
            return await _context.Profiles
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Models.Profiles>> GetByUserIdAsync(string userId)
        {
            return await _context.Profiles.Where(p => p.UserId == userId).ToListAsync();
        }

        public async Task AddAsync(Models.Profiles profiles)
        {
            await _context.Profiles.AddAsync(profiles);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Models.Profiles profiles)
        {
            _context.Profiles.Update(profiles);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Models.Profiles profiles)
        {
            _context.Profiles.Remove(profiles);
            await _context.SaveChangesAsync();
        }


    }
}
