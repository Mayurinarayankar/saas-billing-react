using Microsoft.AspNetCore.Mvc;

namespace SaaSBillingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Test()
        {
            return Ok("API Working");
        }
    }
}