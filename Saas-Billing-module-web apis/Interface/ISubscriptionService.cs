namespace Saas_Billing_module_web_apis.Interfaces
{
    public interface ISubscriptionService
    {
        Task Subscribe(int userId, int planId);
    }
}