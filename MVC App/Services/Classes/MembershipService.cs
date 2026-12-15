using AutoMapper;
using GymManagement.ViewModels.Memberships;
using MVC_App.Entities;
using MVC_App.Repositories.Interfaces;
using MVC_App.Services.Interfaces;

namespace MVC_App.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository membershipRepository;
        private readonly IMemberRepository memberRepository;
        private readonly IPlanRepository planRepository;
        private readonly IMapper mapper;
        public MembershipService(IMembershipRepository membershipRepository
                                    ,IMemberRepository memberRepository
                                    ,IPlanRepository planRepository
                                    , IMapper mapper)
        {
            this.membershipRepository = membershipRepository;
            this.memberRepository = memberRepository;
            this.planRepository = planRepository;
            this.mapper = mapper;
        }

        public async Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct = default)
        {
            var membership = await membershipRepository.GetFirstOrDefault(M => M.Id == membershipId && M.EndDate >DateTime.Now , ct );

            if (membership is null) return false;
            if (membership.StartDate > DateTime.Now)
            {
                return await membershipRepository.DeleteAsync(membership, ct) > 0;
            }
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                return await memberRepository.UpdateAsync(ct) > 0;
            }
        }

        public async Task<bool> CreateMembershipAsync(CreateMemberShipViewModel createMembership, CancellationToken ct = default)
        {
            if (!await memberRepository.AnyAsync(M => M.Id == createMembership.MemberId, ct))
                return false;

            var plan = await planRepository.GetByIdAsync(createMembership.PlanId, ct);
            if (plan is null || !plan.IsActive)
                return false;

            var startDate = createMembership.StartDate ?? DateTime.Today;
            if (startDate.Date < DateTime.Today)
                return false;

            var latestEndDate = await membershipRepository.GetLatestEndDateAsync(createMembership.MemberId, DateTime.Now);
            if (latestEndDate.HasValue && startDate < latestEndDate.Value)
                startDate = latestEndDate.Value;

            var membership = new Membership()
            {
                MemberId = createMembership.MemberId,
                PlanId = createMembership.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };

            return await membershipRepository.AddAsync(membership, ct) > 0;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var memberships = await membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(null,ct);
            var membershipViewModel = mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
            return membershipViewModel;
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownAsync(CancellationToken ct = default)
        {
            var members = await memberRepository.GetAllAsync();
            return mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await planRepository.GetAllAsync(p => p.IsActive == true , ct);
            return mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }

       
    }
}
