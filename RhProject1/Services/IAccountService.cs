using Microsoft.AspNetCore.Identity;
using RhProject1.Models;
using RhProject1.ViewModels;

namespace RhProject1.Services
{
    public interface IAccountService
    {
        Task<IdentityResult> RegisterUserAsync(RegisterViewModel model);
       // Task<string> GenerateEmailConfirmationTokenAsync(Utilisateur user);
        Task<IdentityResult> ConfirmEmailAsync(Guid userId, string token);
        Task<SignInResult> LoginUserAsync(LoginViewModel model);
        Task LogoutUserAsync();
        Task SendEmailConfirmationAsync(string email);
        Task<ProfileViewModel> GetUserProfileByEmailAsync(string email);
    }
}
