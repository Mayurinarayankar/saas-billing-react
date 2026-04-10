using Saas_Billing_module_web_apis.Model;

namespace Saas_Billing_module_web_apis.Interfaces
{
    public interface ISubscriptionRepository
    {
        Task AddSubscription(Subscription subscription);

        Task AddInvoice(Invoice invoice);
    }
}