using Saas_Billing_module_web_apis.Interfaces;
using Saas_Billing_module_web_apis.Model;


    public class SubscriptionService : ISubscriptionService
    {
        private readonly ISubscriptionRepository _repo;
        private readonly IPlanRepository _planRepo;

        public SubscriptionService(
            ISubscriptionRepository repo,
            IPlanRepository planRepo)
        {
            _repo = repo;
            _planRepo = planRepo;
        }

        public async Task Subscribe(int userId, int planId)
        {
            var plans = await _planRepo.GetPlans();

            var plan = plans.FirstOrDefault(x => x.Id == planId);

            if (plan == null)
                throw new Exception("Plan not found");

            var start = DateTime.UtcNow;
            var end = start.AddDays(plan.Duration);

            var subscription = new Subscription
            {
                UserId = userId,
                PlanId = planId,
                StartDate = start,
                EndDate = end
            };

            await _repo.AddSubscription(subscription);

            var invoice = new Invoice
            {
                UserId = userId,
                Amount = plan.Price,
                InvoiceNumber = Guid.NewGuid().ToString(),
                Date = DateTime.UtcNow
            };

            await _repo.AddInvoice(invoice);
        }
    }