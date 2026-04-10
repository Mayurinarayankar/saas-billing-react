using Microsoft.EntityFrameworkCore;
using Saas_Billing_module_web_apis.Data;
using Saas_Billing_module_web_apis.Interfaces;
using Saas_Billing_module_web_apis.Model;


namespace Saas_Billing_module_web_apis.Repository
{
    public class SubscriptionRepository : ISubscriptionRepository
    {
        private readonly AppDbContext _context;

        public SubscriptionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task Subscribe(int userId, int planId)
        {
            var sub = new Subscription
            {
                UserId = userId,
                PlanId = planId,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(1)
            };

            _context.Subscriptions.Add(sub);

            await _context.SaveChangesAsync();
        }
    }
}