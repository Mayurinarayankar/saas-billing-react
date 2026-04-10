using Microsoft.EntityFrameworkCore;
using Saas_Billing_module_web_apis.Data;
using Saas_Billing_module_web_apis.Interfaces;
using Saas_Billing_module_web_apis.Model;

namespace Saas_Billing_module_web_apis.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> Register(RegisterDto registerDto)
        {
            _context.Users.Add(new User
            {
                Name = registerDto.Name,
                Email = registerDto.Email,
                Password = registerDto.Password
            });
            await _context.SaveChangesAsync();
            return await _context.Users
                .FirstOrDefaultAsync(x => x.Email == registerDto.Email);
        }

        public async Task<User> Login(string email, string password)
        {
            return await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Email == email &&
                    x.Password == password);
        }
    }
}