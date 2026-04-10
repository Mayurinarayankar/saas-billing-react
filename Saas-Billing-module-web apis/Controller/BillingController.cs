using Microsoft.AspNetCore.Mvc;
using Saas_Billing_module_web_apis.Interfaces;

namespace Saas_Billing_module_web_apis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BillingController : ControllerBase
    {
        private readonly IBillingService _service;

        public BillingController(IBillingService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetBilling(int userId)
        {
            var data = await _service.GetBilling(userId);

            return Ok(data);
        }
    }
}