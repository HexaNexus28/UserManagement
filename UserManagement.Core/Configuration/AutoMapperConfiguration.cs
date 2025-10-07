using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UserManagement.Core.Mappings;


namespace UserManagement.Core.Configuration
{
    public static class AutoMapperConfiguration
    {
        /*public static MapperConfiguration CreateConfiguration()
        {
            return new MapperConfiguration(cfg =>
            {
                // Ajouter tous les profils
                cfg.AddProfile<UserMappingProfile>();
                cfg.AddProfile<RoleMappingProfile>();

                // Configuration globale
                cfg.AllowNullCollections = true;
                cfg.AllowNullDestinationValues = true;
            });
        }*/

        /// <summary>
        /// Valide la configuration (à appeler dans les tests)
        /// </summary>
        public static void ValidateConfiguration(MapperConfiguration config)
        {
            config.AssertConfigurationIsValid();
        }
    }


}
