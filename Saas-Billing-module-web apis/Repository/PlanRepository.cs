using Microsoft.EntityFrameworkCore;
using Saas_Billing_module_web_apis.Data;
using Saas_Billing_module_web_apis.Interfaces;
using Saas_Billing_module_web_apis.Model;

namespace Saas_Billing_module_web_apis.Repository
{
    public class PlanRepository : IPlanRepository
    {
        private readonly AppDbContext _context;

        public PlanRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Plan>> GetPlans()
        {
            return await _context.Plans.ToListAsync();
        }
    }
}