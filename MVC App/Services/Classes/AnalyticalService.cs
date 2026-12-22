using MVC_App.Repositories.Interfaces;
using MVC_App.Services.Interfaces;
using MVC_App.ViewModels.AnalyticalModels;

namespace MVC_App.Services.Classes
{
    public class AnalyticalService : IAnalyticalService
    {
        private readonly IMemberRepository memberRepository;
        private readonly ITrainerRepository trainerRepository;
        private readonly IMembershipRepository membershipRepository;
        private readonly ISessionRepository sessionRepository;
        private readonly IPlanRepository planRepository;

        public AnalyticalService(IMemberRepository memberRepository , ITrainerRepository trainerRepository , IMembershipRepository membershipRepository , ISessionRepository sessionRepository, IPlanRepository planRepository)
        {
            this.memberRepository = memberRepository;
            this.trainerRepository = trainerRepository;
            this.membershipRepository = membershipRepository;
            this.sessionRepository = sessionRepository;
            this.planRepository = planRepository;
        }
        public async Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default)
        {
            var activePlans = await planRepository.GetAllAsync(P => P.IsActive);
            return new AnalyticalViewModel
            {
                TotalMembers = await memberRepository.CountAsync(null, ct),
                TotalTrainers = await trainerRepository.CountAsync(null, ct),
                ActiveMembers = await memberRepository.CountAsync(M => M.MemberSubscription.Any(s => s.StartDate <= DateTime.Now && s.EndDate > DateTime.Now)),
                UpcomingSessions = await sessionRepository.CountAsync(s => s.StartDate > DateTime.Now),
                OngoingSessions = await sessionRepository.CountAsync(s => s.StartDate <= DateTime.Now && s.EndDate > DateTime.Now),
                CompletedSessions = await sessionRepository.CountAsync(s => s.EndDate <= DateTime.Now),
                ActivePlans = activePlans.Count()

            };

        }
    }
}
