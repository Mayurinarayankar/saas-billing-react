using Microsoft.EntityFrameworkCore;
using Saas_Billing_module_web_apis.Data;
using Saas_Billing_module_web_apis.Interfaces;
using Saas_Billing_module_web_apis.Model;


namespace Saas_Billing_module_web_apis.Repository
{
    public class BillingRepository : IBillingRepository
    {
        private readonly AppDbContext _context;

        public BillingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Invoice>> GetBilling(int userId)
        {
            return await _context.Invoices
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }
    }
}