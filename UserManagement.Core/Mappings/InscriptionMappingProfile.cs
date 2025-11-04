using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.Entities;

namespace UserManagement.Core.Mappings
{
    public class InscriptionMappingProfile : Profile
    {
        public InscriptionMappingProfile() 
        {
            CreateMap<InscriptionResponseDto, Inscription>()
              .ForMember(dest => dest.Billets, opt => opt.Ignore())
              .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<Inscription, InscriptionResponseDto>();

            CreateMap<CreateInscriptionDto, Inscription>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.DateInscription, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<UpdateInscriptionDto, Inscription>()
               .ForMember(dest => dest.Id, opt => opt.Ignore())
               .ForMember(dest => dest.DateInscription, opt => opt.MapFrom(src => DateTime.UtcNow));

        }

    }
}
