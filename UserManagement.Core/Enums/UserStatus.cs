using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.Enums
{
   public enum  UserStatus
    {
        /// <summary>
        /// Compte actif et fonctionnel
        /// </summary>
        Active = 1,

        /// <summary>
        /// Compte désactivé temporairement
        /// </summary>
        Inactive = 2,

        /// <summary>
        /// Compte suspendu pour violation des règles
        /// </summary>
        Suspended = 3,

        /// <summary>
        /// En attente de vérification email
        /// </summary>
        PendingVerification = 4,

        /// <summary>
        /// Compte verrouillé après trop de tentatives
        /// </summary>
        Locked = 5,

        /// <summary>
        /// Compte supprimé (soft delete)
        /// </summary>
        Deleted = 6,

        /// <summary>
        /// Compte archivé (inactif depuis longtemps)
        /// </summary>
        Archived = 7
    }

    /// <summary>
    /// Extensions pour UserStatus
    /// </summary>
    public static class UserStatusExtensions
    {
        /// <summary>
        /// Obtient le libellé lisible du statut
        /// </summary>
        public static string GetDisplayName(this UserStatus status)
        {
            return status switch
            {
                UserStatus.Active => "Active",
                UserStatus.Inactive => "Inactive",
                UserStatus.Suspended => "Suspended",
                UserStatus.PendingVerification => "Pending Verification",
                UserStatus.Locked => "Locked",
                UserStatus.Deleted => "Deleted",
                UserStatus.Archived => "Archived",
                _ => status.ToString()
            };
        }

        /// <summary>
        /// Vérifie si le statut permet la connexion
        /// </summary>
        public static bool CanLogin(this UserStatus status)
        {
            return status == UserStatus.Active;
        }

        /// <summary>
        /// Vérifie si le statut est récupérable
        /// </summary>
        public static bool IsRecoverable(this UserStatus status)
        {
            return status != UserStatus.Deleted;
        }

    }
    public enum AuditActionType
    {
        Create = 1,
        Read = 2,
        Update = 3,
        Delete = 4,
        Login = 5,
        Logout = 6,
        PasswordChange = 7,
        PermissionChange = 8,
        Export = 9,
        Import = 10
    }

    /// <summary>
    /// Niveaux de sécurité pour les mots de passe
    /// </summary>
    public enum PasswordStrength
    {
        VeryWeak = 0,
        Weak = 1,
        Fair = 2,
        Strong = 3,
        VeryStrong = 4
    }

    /// <summary>
    /// Types de notification
    /// </summary>
    public enum NotificationType
    {
        Email = 1,
        SMS = 2,
        Push = 3,
        InApp = 4
    }

    /// <summary>
    /// Ordre de tri
    /// </summary>
    public enum SortOrder
    {
        Ascending = 0,
        Descending = 1
    }

    /// <summary>
    /// Types de token
    /// </summary>
    public enum TokenType
    {
        AccessToken = 1,
        RefreshToken = 2,
        EmailVerification = 3,
        PasswordReset = 4,
        TwoFactorAuth = 5
    }

}
