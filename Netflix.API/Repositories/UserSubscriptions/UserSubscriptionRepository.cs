using Microsoft.EntityFrameworkCore;
using Netflix.API.Data;

namespace Netflix.API.Repositories.UserSubscriptions
{
    public class UserSubscriptionRepository
    {
        private readonly ApplicationDbContext _context;

        public UserSubscriptionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Models.UserSubscriptions?> GetByIdAsync(string id)
        {
            return await _context.UserSubscriptions.Include(us => us.Plan).FirstOrDefaultAsync(us => us.Id == id);
        }

        public async Task<List<Models.UserSubscriptions>> GetByUserIdAsync(string userId)
        {
            return await _context.UserSubscriptions.Include(us => us.Plan).Where(us => us.UserId == userId).ToListAsync();
        }

        public async Task<Models.UserSubscriptions?> GetActiveByUserIdAsync(string userId)
        {
            return await _context.UserSubscriptions.Include(us => us.Plan).FirstOrDefaultAsync(us => us.UserId == userId && us.Status == "Active" && us.EndDate > DateTime.UtcNow);
        }

        public async Task AddAsync(Models.UserSubscriptions userSubscriptions)
        {
            await _context.UserSubscriptions.AddAsync(userSubscriptions);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Models.UserSubscriptions userSubscriptions)
        {
            _context.UserSubscriptions.Update(userSubscriptions);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Models.UserSubscriptions userSubscriptions)
        {
            _context.UserSubscriptions.Remove(userSubscriptions);
            await _context.SaveChangesAsync();
        }
    }
}
