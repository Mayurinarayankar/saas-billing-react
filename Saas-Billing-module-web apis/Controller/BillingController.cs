using Microsoft.AspNetCore.Mvc;
using Saas_Billing_module_web_apis.Interfaces;

namespace SaaSBillingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BillingController : ControllerBase
    {
        private readonly IBillingRepository _repo;

        public BillingController(IBillingRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetBilling(int userId)
        {
            var data = await _repo.GetBilling(userId);

            return Ok(data);
        }
    }
}