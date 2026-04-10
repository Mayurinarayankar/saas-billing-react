using Saas_Billing_module_web_apis.Model;

namespace Saas_Billing_module_web_apis.Interfaces
{
    public interface IAuthService
    {
        Task<User> Register(User user);

        Task<User> Login(string email, string password);
    }
}