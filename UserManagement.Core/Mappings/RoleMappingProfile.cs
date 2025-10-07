using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.Entities;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;



namespace UserManagement.Core.Mappings
{
    public class RoleMappingProfile : Profile
    {
        /*public RoleMappingProfile()
        {
            // Role -> RoleResponseDto
            CreateMap<Role, RoleResponseDto>()
                .ForMember(dest => dest.UserCount,
                    opt => opt.MapFrom(src => src.Users != null ? src.Users.Count : 0))
                .ForMember(dest => dest.Permissions,
                    opt => opt.MapFrom(src => src.Permissions != null
                        ? src.Permissions.Select(p => p.Name).ToList()
                        : new List<string>()));

            // CreateRoleDto -> Role
            CreateMap<CreateRoleDto, Role>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            // UpdateRoleDto -> Role
            CreateMap<UpdateRoleDto, Role>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }*/

    }
}
