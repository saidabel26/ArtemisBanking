using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace ArtemisBanking.Infrastructure.Identity.Services
{
    public class AccountServiceForWebAPP : IAccountServiceForWebApp
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        public AccountServiceForWebAPP(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<LoginResponseDto> AuthenticateAsync(LoginDto loginDto)
        {
            var response = new LoginResponseDto();
            var user = await _userManager.FindByNameAsync(loginDto.UserName);
            if (user == null)
            {
                response.HasError = true;
                response.Errors.Add($"No existe una cuenta con el usuario: {loginDto.UserName}");
                return response;
            }
            if (!user.EmailConfirmed || !user.Activo)
            {
                response.HasError = true;
                response.Errors.Add($"La cuenta {loginDto.UserName} no está activa, revise su correo para activarla");
                return response;
            }

            if (await _userManager.IsInRoleAsync(user, "Commerce"))
            {
                response.HasError = true;
                response.Errors.Add("Este usuario solo tiene acceso a la API.");
                return response;
            }
            var result = await _signInManager.PasswordSignInAsync(user.UserName ?? string.Empty, loginDto.Password, isPersistent: false, lockoutOnFailure: true);
            if (!result.Succeeded)
            {
                response.HasError = true;
                if (result.IsLockedOut)
                {
                    response.Errors.Add($"Su cuenta {loginDto.UserName} ha sido bloqueada por múltiples intentos fallidos. Intente en 10 minutos o resetee su contraseña.");
                }
                else
                {
                    response.Errors.Add($"Credenciales inválidas para el usuario: {user.UserName}");
                }
                return response;
            }

            var roles = await _userManager.GetRolesAsync(user);
            response.Id = user.Id;
            response.Email = user.Email ?? string.Empty;
            response.UserName = user.UserName ?? string.Empty;
            response.FirstName = user.Nombre;
            response.LastName = user.Apellido;
            response.IsVerified = user.EmailConfirmed;
            response.Roles = roles.ToList();
            return response;
        }

        public async Task SignOutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}
