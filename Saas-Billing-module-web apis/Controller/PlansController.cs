using Microsoft.AspNetCore.Mvc;
using Saas_Billing_module_web_apis.Interfaces;


namespace SaaSBillingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlansController : ControllerBase
    {
        private readonly IPlanRepository _repo;

        public PlansController(IPlanRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetPlans()
        {
            var plans = await _repo.GetPlans();

            return Ok(plans);
        }
    }
}