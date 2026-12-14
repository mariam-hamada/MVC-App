using AutoMapper;
using MVC_App.Entities;
using MVC_App.ViewModels.Member;
using MVC_App.ViewModels.Trainer;

namespace MVC_App.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
           MemberMapping();
           TrainerMapping();
        }
        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
             .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
             .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
             {
                 BuildingNumber = src.BuildingNumber,
                 Street = src.Street,
                 City = src.City
             }));

            CreateMap<Member , UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));


            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Name, otp => otp.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Street = S.Street;
                    D.Address.City = S.City;
                    D.UpdatedAt = DateTime.Now;
                });
        }
        private void TrainerMapping()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.Specialties , opt => opt.MapFrom(src => src.Speciality)) 

                .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                   src.Address == null
                       ? string.Empty
                       : $"{src.Address.BuildingNumber} {src.Address.Street}, {src.Address.City}".Trim()))
                    .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.CreatedAt)); 



            CreateMap<CreateTrainerViewModel, Trainer>()
             .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
             .ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => src.Specialties))
             .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
             {
                 BuildingNumber = src.BuildingNumber,
                 Street = src.Street,
                 City = src.City
             }));

            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Speciality));



            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(dest => dest.Name, otp => otp.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Street = S.Street;
                    D.Address.City = S.City;
                    D.UpdatedAt = DateTime.Now;
                }).ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => src.Specialties));
        }

    }
}
