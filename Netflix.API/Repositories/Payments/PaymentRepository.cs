using Microsoft.EntityFrameworkCore;
using Netflix.API.Data;

namespace Netflix.API.Repositories.Payments
{
    public class PaymentRepository
    {
        private readonly ApplicationDbContext _context;
        public PaymentRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Models.Payments?> GetByIdAsync(string id)
        {
            return await _context.Payments.FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<List<Models.Payments>> GetByUserSubscriptionIdAsync(string subscriptionId)
        {
            return await _context.Payments.Where(p => p.UserSubscriptionId == subscriptionId).ToListAsync();
        }

        public async Task AddAsync(Models.Payments payments)
        {
            await _context.Payments.AddAsync(payments);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Models.Payments payments)
        {
            _context.Payments.Update(payments);
            await _context.SaveChangesAsync();
        }
    }
}
