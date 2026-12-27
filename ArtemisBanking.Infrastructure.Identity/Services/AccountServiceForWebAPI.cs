using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ArtemisBanking.Infrastructure.Identity.Entities;
using ArtemisBanking.Infrastructure.Shared.Services;
using Microsoft.AspNetCore.Identity;

namespace ArtemisBanking.Infrastructure.Identity.Services
{
    public class AccountServiceForWebAPI : BaseAccountService
    {
        private readonly IAppEmailSender _email;
        public AccountServiceForWebAPI(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IAppEmailSender email, Microsoft.Extensions.Options.IOptions<ArtemisBanking.Core.Domain.Settings.JwtSettings> jwt)
            : base(userManager, signInManager, jwt)
        {
            _email = email;
        }

        public async Task<(bool ok, string error, string? jwt)> LoginAsync(string userName, string password)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null) return (false, "Usuario o contraseña incorrectos", null);
            if (!user.Activo) return (false, "Cuenta inactiva. Debe activar su cuenta desde el correo.", null);
            var valid = await _userManager.CheckPasswordAsync(user, password);
            if (!valid) return (false, "Usuario o contraseña incorrectos", null);
            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Any(role => role is "Admin" or "Commerce")) return (false, "Sin acceso a la API.", null);
            var jwt = await BuildJwtAsync(user);
            return (true, string.Empty, jwt);
        }

        public async Task<(bool ok, string error)> ConfirmAccountAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return (false, "Token o usuario inválido");
            var res = await _userManager.ConfirmEmailAsync(user, token);
            if (!res.Succeeded) return (false, "Token inválido");
            user.Activo = true;
            await _userManager.UpdateAsync(user);
            return (true, string.Empty);
        }

        /// <summary>
        /// Confirma cuenta usando solo el token. 
        /// NOTA: ASP.NET Identity no permite validar tokens sin el userId, 
        /// por lo que intentamos con todos los usuarios inactivos.
        /// En producción, considerar usar tokens JWT personalizados con userId embebido.
        /// </summary>
        public async Task<(bool ok, string error)> ConfirmAccountByTokenAsync(string token)
        {
            // Buscar usuarios inactivos y no confirmados
            var inactiveUsers = _userManager.Users.Where(u => !u.Activo && !u.EmailConfirmed).ToList();
            
            foreach (var user in inactiveUsers)
            {
                var res = await _userManager.ConfirmEmailAsync(user, token);
                if (res.Succeeded)
                {
                    user.Activo = true;
                    await _userManager.UpdateAsync(user);
                    return (true, string.Empty);
                }
            }
            
            return (false, "Token inválido o expirado");
        }

        public async Task<(bool ok, string error)> SendResetTokenAsync(string userName)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null) return (false, "Usuario inválido");
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var body = $"Su token de reseteo es: {token}";
            await _email.SendAsync(user.Email!, "Token de reseteo", body);
            user.Activo = false;
            if (!(await _userManager.UpdateAsync(user)).Succeeded) return (false, "No se pudo iniciar el restablecimiento.");
            return (true, string.Empty);
        }

        public async Task<(bool ok, string error)> ResetPasswordAsync(string userId, string token, string password, string confirmPassword)
        {
            if (password != confirmPassword) return (false, "Las contraseñas no coinciden");
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return (false, "Usuario inválido");
            var res = await _userManager.ResetPasswordAsync(user, token, password);
            if (!res.Succeeded) return (false, string.Join(";", res.Errors.Select(e => e.Description)));
            user.Activo = true;
            user.EmailConfirmed = true; // permitir login en WebApp tras reset
            await _userManager.UpdateAsync(user);
            return (true, string.Empty);
        }
    }
}
