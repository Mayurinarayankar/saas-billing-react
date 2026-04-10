namespace Saas_Billing_module_web_apis.Interfaces
{
    public interface ISubscriptionRepository
    {
        Task Subscribe(int userId, int planId);
    }
}