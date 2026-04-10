using Saas_Billing_module_web_apis.Interfaces;
using Saas_Billing_module_web_apis.Model;

public class PlanService : IPlanService
{
    private readonly IPlanRepository _planRepository;
    public PlanService(IPlanRepository planRepository)
    {
        _planRepository = planRepository;
    }
    
    public async Task<List<Plan>> GetPlans()
    {
        return await _planRepository.GetPlans();
    }
    
}