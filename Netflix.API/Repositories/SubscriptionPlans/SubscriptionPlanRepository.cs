using Microsoft.EntityFrameworkCore;
using Netflix.API.Data;

namespace Netflix.API.Repositories.SubscriptionPlans
{
    public class SubscriptionPlanRepository
    {
        private readonly ApplicationDbContext _context;

        public SubscriptionPlanRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Models.SubscriptionPlans?> GetByIdAsync(string id)
        {
            return await _context.SubscriptionPlans
       .Include(p => p.UserSubscriptions)
       .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Models.SubscriptionPlans>> GetAllAsync()
        {
            return await _context.SubscriptionPlans.ToListAsync();
        }


        public async Task AddAsync(Models.SubscriptionPlans plan)
        {
            await _context.SubscriptionPlans.AddAsync(plan);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Models.SubscriptionPlans plan)
        {
            _context.SubscriptionPlans.Update(plan);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Models.SubscriptionPlans plan)
        {
            _context.SubscriptionPlans.Remove(plan);
            await _context.SaveChangesAsync();
        }
    }
}
