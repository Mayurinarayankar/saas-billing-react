using Saas_Billing_module_web_apis.Interfaces;
using Saas_Billing_module_web_apis.Model;


    public class BillingService : IBillingService
    {
        private readonly IBillingRepository _repo;

        public BillingService(IBillingRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Invoice>> GetBilling(int userId)
        {
            return await _repo.GetBilling(userId);
        }
    }
