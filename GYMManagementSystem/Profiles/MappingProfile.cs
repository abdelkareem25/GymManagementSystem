using AutoMapper;
using GYMManagementSystem.Entites;
using GYMManagementSystem.ViewModels.Members;

namespace GYMManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(d => d.Name, o => o.MapFrom(s => s.MemberShips.Select(mp => mp.Plan.Name).FirstOrDefault()))
                .ForMember(d => d.MembershipStartDate,
                    o => o.MapFrom(s => s.MemberShips.Any()
                        ? s.MemberShips.First().StartDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipEndDate,
                    o => o.MapFrom(s => s.MemberShips.Any()
                        ? s.MemberShips.First().EndDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipStatus, opt => opt.Ignore());
        }
    }
}
