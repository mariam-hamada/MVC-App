using AutoMapper;
using Member = MVC_App.Entities.Member;
using MVC_App.Repositories.Interfaces;
using MVC_App.Services.Interfaces;
using MVC_App.ViewModels.Member;

namespace MVC_App.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepository;
        private readonly IMapper mapper;
        private readonly IMembershipRepository membershipRepository;
        private readonly IAttachmentService attachmentService;

        public MemberService(IMemberRepository memberRepository, IMapper mapper, IMembershipRepository membershipRepository , IAttachmentService attachmentService)
        {
            this.memberRepository = memberRepository;
            this.mapper = mapper;
            this.membershipRepository = membershipRepository;
            this.attachmentService = attachmentService;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await memberRepository.GetAllAsync(ct);
            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);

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

        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await memberRepository.AnyAsync(m => m.Email == createMember.Email))
                return false;
            if (await memberRepository.AnyAsync(m => m.Phone == createMember.Phone))
                return false;


            using var stream = createMember.PhotoFile.OpenReadStream();
            var photo = await attachmentService.UploadAsync(stream, createMember.PhotoFile.FileName, "MembersPhoto");
            
            var member = mapper.Map<MVC_App.Entities.Member>(createMember);
            member.Photo = photo;

            var result = await memberRepository.AddAsync(member, ct) > 0;

            if (result == false)
            {
                attachmentService.Delete(member.Photo, "MembersPhoto");
            }
            return result;
        }

        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepository.GetFirstOrDefault(M => M.Id == id, ct);
            
            if (member == null)
                return null;

            var memberVM = mapper.Map<UpdateMemberViewModel>(member);
            return memberVM;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await memberRepository.GetFirstOrDefault(M => M.Id == id, ct);
            if (member == null)
                return false;
            if (await memberRepository.AnyAsync(m => m.Email == updateMember.Email && m.Id != id))
                return false;
            if (await memberRepository.AnyAsync(m => m.Phone == updateMember.Phone && m.Id != id))
                return false;

            mapper.Map(updateMember, member);
            return await memberRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepository.GetFirstOrDefault(M => M.Id == id, ct);
            if (member == null)
                return false;

            var flag = await membershipRepository.AnyAsync(m => m.MemberId == id && m.EndDate > DateTime.Now, ct);
            if (flag)
                return false;

            var result = await memberRepository.DeleteAsync(member, ct) > 0;
            if (result && member.Photo is not null)
            {
                attachmentService.Delete(member.Photo, "MembersPhoto");
            }
            return result;

        }

        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await memberRepository.GetPhotoAsync(memberId, ct);
        }
    }
}