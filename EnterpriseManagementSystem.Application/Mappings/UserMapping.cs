using AutoMapper;
using EnterpriseManagementSystem.Application.DTOs;
using EnterpriseManagementSystem.Domain.Entities;

namespace EnterpriseManagementSystem.Application.Mappings
{
    public class USerMapping : Profile
    {
        public USerMapping()
        {
            CreateMap<User, UserDTO>();
            CreateMap<UserDTO, User>();
        }
    }
}
