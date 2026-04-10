using Microsoft.AspNetCore.Mvc;
using Saas_Billing_module_web_apis.Interfaces;

namespace SaaSBillingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubscriptionController : ControllerBase
    {
        private readonly ISubscriptionService _service;

        public SubscriptionController(ISubscriptionService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Subscribe(int userId, int planId)
        {
            await _service.Subscribe(userId, planId);

            return Ok("Subscribed Successfully");
        }
    }
}