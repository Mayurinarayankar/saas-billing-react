using Saas_Billing_module_web_apis.Interfaces;
using Saas_Billing_module_web_apis.Model;


    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repo;

        public AuthService(IAuthRepository repo)
        {
            _repo = repo;
        }

        public async Task<User> Register(User user)
        {
            // business logic

            if (string.IsNullOrEmpty(user.Email))
                throw new Exception("Email required");

            return await _repo.Register(user);
        }

        public async Task<User> Login(string email, string password)
        {
            return await _repo.Login(email, password);
        }
    }
