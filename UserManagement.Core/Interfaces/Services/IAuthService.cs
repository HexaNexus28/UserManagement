using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;

namespace UserManagement.Core.Interfaces.Services
{
    public interface IAuthService
    {
        public interface IAuthService
        {
            // ========== Authentification ==========

            /// <summary>
            /// Authentifie un utilisateur et génère les tokens
            /// </summary>
            /// <param name="dto">Informations de connexion</param>
            /// <param name="ipAddress">Adresse IP du client</param>
            /// <param name="userAgent">User agent du navigateur</param>
            Task<ApiResponse<LoginResponseDto>> LoginAsync(
                LoginRequestDto dto,
                string? ipAddress = null,
                string? userAgent = null);

            /// <summary>
            /// Inscrit un nouvel utilisateur
            /// </summary>
            Task<ApiResponse<UserResponseDto>> RegisterAsync(RegisterRequestDto dto);

            /// <summary>
            /// Déconnecte un utilisateur (invalidation des tokens)
            /// </summary>
            Task<ApiResponse<bool>> LogoutAsync(int userId, string? refreshToken = null);

            /// <summary>
            /// Déconnecte de tous les appareils
            /// </summary>
            Task<ApiResponse<bool>> LogoutAllDevicesAsync(int userId);

            // ========== Gestion des Tokens ==========

            /// <summary>
            /// Renouvelle l'access token avec le refresh token
            /// </summary>
            Task<ApiResponse<LoginResponseDto>> RefreshTokenAsync(
                string refreshToken,
                string? ipAddress = null);

            /// <summary>
            /// Valide un token JWT
            /// </summary>
         //   Task<ApiResponse<TokenValidationResultDto>> ValidateTokenAsync(string token);

            /// <summary>
            /// Révoque un refresh token
            /// </summary>
            Task<ApiResponse<bool>> RevokeRefreshTokenAsync(string refreshToken);

            // ========== Récupération de mot de passe ==========

            /// <summary>
            /// Initie la procédure de récupération de mot de passe
            /// </summary>
            Task<ApiResponse<bool>> ForgotPasswordAsync(string email);

            /// <summary>
            /// Réinitialise le mot de passe avec un token
            /// </summary>
            Task<ApiResponse<bool>> ResetPasswordAsync(string token, string newPassword);

            /// <summary>
            /// Valide un token de réinitialisation
            /// </summary>
            Task<ApiResponse<bool>> ValidateResetTokenAsync(string token);

            // ========== Vérification email ==========

            /// <summary>
            /// Envoie un email de vérification
            /// </summary>
            Task<ApiResponse<bool>> SendVerificationEmailAsync(int userId);

            /// <summary>
            /// Vérifie l'email avec un token
            /// </summary>
            Task<ApiResponse<bool>> VerifyEmailAsync(string token);

            // ========== Authentification à deux facteurs ==========

            /// <summary>
            /// Active l'authentification à deux facteurs
            /// </summary>
          //  Task<ApiResponse<TwoFactorSetupDto>> EnableTwoFactorAsync(int userId);

            /// <summary>
            /// Désactive l'authentification à deux facteurs
            /// </summary>
            Task<ApiResponse<bool>> DisableTwoFactorAsync(int userId, string code);

            /// <summary>
            /// Vérifie un code 2FA
            /// </summary>
            Task<ApiResponse<bool>> VerifyTwoFactorCodeAsync(int userId, string code);

            /// <summary>
            /// Génère des codes de récupération 2FA
            /// </summary>
            Task<ApiResponse<List<string>>> GenerateRecoveryCodesAsync(int userId);

            // ========== Méthodes utilitaires ==========

            /// <summary>
            /// Génère un token JWT
            /// </summary>
            string GenerateJwtToken(int userId, string username, string role);

            /// <summary>
            /// Génère un refresh token
            /// </summary>
            string GenerateRefreshToken();

            /// <summary>
            /// Hash un mot de passe
            /// </summary>
            string HashPassword(string password);

            /// <summary>
            /// Vérifie un mot de passe contre son hash
            /// </summary>
            bool VerifyPassword(string password, string hash);

            /// <summary>
            /// Génère un token de réinitialisation
            /// </summary>
            string GenerateResetToken();

            /// <summary>
            /// Obtient les claims d'un token
            /// </summary>
            Task<Dictionary<string, string>> GetTokenClaimsAsync(string token);

            // ========== Sécurité et Audit ==========

            /// <summary>
            /// Enregistre une tentative de connexion
            /// </summary>
            Task LogLoginAttemptAsync(string username, bool success, string? ipAddress);

            /// <summary>
            /// Vérifie si un compte est verrouillé
            /// </summary>
            Task<bool> IsAccountLockedAsync(string username);

            /// <summary>
            /// Obtient les sessions actives d'un utilisateur
            /// </summary>
           // Task<ApiResponse<List<ActiveSessionDto>>> GetActiveSessionsAsync(int userId);

            /// <summary>
            /// Termine une session spécifique
            /// </summary>
            Task<ApiResponse<bool>> TerminateSessionAsync(int userId, string sessionId);

        }
    }
    }
