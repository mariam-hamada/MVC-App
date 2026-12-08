using MVC_App.Entities;
using MVC_App.Repositories.Classes;
using MVC_App.Repositories.Interfaces;
using MVC_App.Services.Interfaces;
using MVC_App.ViewModels.Plan;
using System.Numerics;

namespace MVC_App.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository planRepository;
        private readonly IMembershipRepository membershipRepository;

        public PlanService(IPlanRepository planRepository , IMembershipRepository membershipRepository)
        {
            this.planRepository = planRepository;
            this.membershipRepository = membershipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plans = await planRepository.GetAllAsync();
            var PlanVM = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
            return PlanVM;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;

            var HasMemberships = await membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships) return null;

            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays
            };
            return PlanVM;
        }
 
        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var planDB = await planRepository.GetByIdAsync(id);
            if (planDB is null || !planDB.IsActive) return false;
            var HasMemberships = await membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships) return false;

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;

            var result = await planRepository.UpdateAsync(ct);

            if (result > 0)
                return true;
            return false;

        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepository.GetByIdAsync(id, ct);
            if (plan is null) return false;

            var HasMemberships = await membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await planRepository.UpdateAsync(ct) > 0;

        }

    }
}
