using MVC_App.Repositories.Interfaces;
using MVC_App.Services.Interfaces;
using MVC_App.ViewModels.Member;

namespace MVC_App.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepository;

        public MemberService( IMemberRepository memberRepository)
        {
            this.memberRepository = memberRepository;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await memberRepository.GetAllAsync(ct);
            var memberVM = members.Select(m => new MemberViewModel ()
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });

            return memberVM;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepository.GetByIdAsync(id, ct);
            if (member == null) return null;

            var memberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"
            };
            return memberVM;
        }
    }
}
