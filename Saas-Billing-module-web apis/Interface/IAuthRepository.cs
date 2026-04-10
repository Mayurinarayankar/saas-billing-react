using Saas_Billing_module_web_apis.Model;

namespace Saas_Billing_module_web_apis.Interfaces
{
    public interface IAuthRepository
    {
        Task<User> Register(User user);

        Task<User> Login(string email, string password);
    }
}