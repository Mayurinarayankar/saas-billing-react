
using Microsoft.AspNetCore.Mvc;
using Saas_Billing_module_web_apis.Interfaces;
using Saas_Billing_module_web_apis.Model;

namespace SaaSBillingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            var result = await _service.Register(user);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(User login)
        {
            var user = await _service.Login(login.Email, login.Password);

            if (user == null)
                return Unauthorized();

            return Ok(user);
        }
    }
}