using AutoMapper;
using GYMManagementSystem.Entites;
using GYMManagementSystem.Repositores.Interfaces;
using GYMManagementSystem.Services.Interfaces;

namespace GYMManagementSystem.Services.Classes
{
    public class MembershipService :  IMembershipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;

        public MembershipService(IMemberShipRepository memberShipRepository, IMapper mapper)
        {
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
        }

    }
}
