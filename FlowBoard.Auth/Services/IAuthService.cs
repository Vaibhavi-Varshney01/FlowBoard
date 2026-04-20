using FlowBoard.Auth.DTOs;
using FlowBoard.Auth.Models;

namespace FlowBoard.Auth.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> Register(RegisterRequest request);
        Task<AuthResponse> Login(LoginRequest request);

        Task<bool> ValidateToken(string token);
        Task<string> RefreshToken(string token);

        Task<ApplicationUser> GetUserByEmail(string email);
        Task<ApplicationUser> GetUserById(string userId);

        Task<ApplicationUser> UpdateProfile(string userId, UpdateProfileRequest request); 
        Task ChangePassword(ChangePasswordRequest request);

        Task DeactivateAccount(string userId);

        Task<List<ApplicationUser>> SearchUsers(string query);
        Task<AuthResponse> HandleOAuthLogin(string email, string fullName, string provider);
    }
}