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
    public class UserProfileMapping : Profile
    {
        /* public UserMappingProfile()
         {
             // ========== Entity vers Response DTOs ==========

             // User -> UserResponseDto
             CreateMap<User, UserResponseDto>()
                 // Mapping explicite pour le nom du rôle
                 .ForMember(dest => dest.RoleName,
                     opt => opt.MapFrom(src => src.Role != null ? src.Role.Name : "User"))
                 // Mapping des permissions
                 .ForMember(dest => dest.Permissions,
                     opt => opt.MapFrom(src => src.Role != null && src.Role.Permissions != null
                         ? src.Role.Permissions.Select(p => p.Name).ToList()
                         : new List<string>()))
                 // Propriétés calculées (FullName et Initials sont auto-calculées)
                 .ForMember(dest => dest.FullName, opt => opt.Ignore())
                 .ForMember(dest => dest.Initials, opt => opt.Ignore())
                 // Mapping conditionnel pour les stats
                 .ForMember(dest => dest.Stats, opt => opt.MapFrom(src =>
                     src.AuditLogs != null && src.AuditLogs.Any()
                         ? new UserStatsDto
                         {
                             TotalLogins = src.AuditLogs.Count(log => log.Action == "LOGIN"),
                             TotalActions = src.AuditLogs.Count(),
                             LastActivityAt = src.AuditLogs.Max(log => log.CreatedAt)
                         }
                         : null));

             // ========== Request DTOs vers Entity ==========

             // RegisterRequestDto -> User
             CreateMap<RegisterRequestDto, User>()
                 // Ignorer les propriétés qui seront définies manuellement
                 .ForMember(dest => dest.Id, opt => opt.Ignore())
                 .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()) // Le hash sera fait dans le service
                 .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true)) // Actif par défaut
                 .ForMember(dest => dest.EmailVerified, opt => opt.MapFrom(src => false))
                 .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                 .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                 .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => 3)) // Role "User" par défaut
                                                                               // Mapping après la création pour audit
                 .AfterMap((src, dest) =>
                 {
                     dest.CreatedBy = "System";
                     dest.SecurityStamp = Guid.NewGuid().ToString();
                 });

             // UpdateUserDto -> User (Mise à jour partielle)
             CreateMap<UpdateUserDto, User>()
                 // Ignorer les champs null (mise à jour partielle)
                 .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

             // ========== Mappings spéciaux ==========

             // User -> User (pour clonage)
             CreateMap<User, User>()
                 .ForMember(dest => dest.Id, opt => opt.Ignore())
                 .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

             // ChangePasswordDto n'a pas de mapping direct car il contient des mots de passe

             // ========== Mappings de collections ==========

             // Pour la pagination
             CreateMap<PagedList<User>, PagedResponse<UserResponseDto>>()
                 .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.ToList()));

             // ========== Mappings inverses (si nécessaire) ==========

             // UserResponseDto -> User (rarement utilisé)
             CreateMap<UserResponseDto, User>()
                 .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                 .ForMember(dest => dest.Role, opt => opt.Ignore())
                 .ForMember(dest => dest.AuditLogs, opt => opt.Ignore())
                 .ReverseMap();
         }
     }*/

        /// <summary>
        /// Classe helper pour la pagination (utilisée dans les repositories)
        /// </summary>
        public class PagedList<T> : List<T>
        {
            public int CurrentPage { get; private set; }
            public int TotalPages { get; private set; }
            public int PageSize { get; private set; }
            public int TotalCount { get; private set; }

            public bool HasPrevious => CurrentPage > 1;
            public bool HasNext => CurrentPage < TotalPages;

            public PagedList(List<T> items, int count, int pageNumber, int pageSize)
            {
                TotalCount = count;
                PageSize = pageSize;
                CurrentPage = pageNumber;
                TotalPages = (int)Math.Ceiling(count / (double)pageSize);
                AddRange(items);
            }

            public static PagedList<T> Create(IQueryable<T> source, int pageNumber, int pageSize)
            {
                var count = source.Count();
                var items = source
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return new PagedList<T>(items, count, pageNumber, pageSize);

            }
        }
    }
}
