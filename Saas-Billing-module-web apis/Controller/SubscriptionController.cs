using Microsoft.AspNetCore.Mvc;
using Saas_Billing_module_web_apis.Interfaces;

namespace SaaSBillingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubscriptionController : ControllerBase
    {
        private readonly ISubscriptionRepository _repo;

        public SubscriptionController(ISubscriptionRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> Subscribe(int userId, int planId)
        {
            await _repo.Subscribe(userId, planId);

            return Ok("Subscribed Successfully");
        }
    }
}