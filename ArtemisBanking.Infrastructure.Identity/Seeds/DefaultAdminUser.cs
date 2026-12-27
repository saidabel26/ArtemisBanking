using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ArtemisBanking.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace ArtemisBanking.Infrastructure.Identity.Seeds
{
    public class DefaultAdminUser
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly Core.Application.Interfaces.IEmailService _mail;
        public DefaultAdminUser(UserManager<AppUser> userManager, Core.Application.Interfaces.IEmailService mail)
        {
            _userManager = userManager;
            _mail = mail;
        }

        public async Task SeedAsync()
        {

            await EnsureUserAsync("admin", "admin@example.test", "Admin", "Demo", "00000000000", "Admin", false);

            await EnsureUserAsync("teller", "teller@example.test", "Teller", "Demo", "00000000001", "Teller", false);

            await EnsureUserAsync("client", "client@example.test", "Client", "Demo", "00000000002", "Client", false);

            await EnsureUserAsync("commerce", "commerce@example.test", "Commerce", "Demo", "00000000003", "Commerce", false);
        }

        private async Task EnsureUserAsync(string userName, string email, string firstName, string lastName, string cedula, string role, bool active)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null)
            {
                user = new AppUser
                {
                    UserName = userName,
                    Email = email,
                    Nombre = firstName,
                    Apellido = lastName,
                    Cedula = cedula,
                    EmailConfirmed = false, // No confirmado hasta activación
                    Activo = active // Ahora FALSE por defecto
                };
                var result = await _userManager.CreateAsync(user, Environment.GetEnvironmentVariable("ARTEMIS_SEED_PASSWORD") ?? throw new InvalidOperationException("Falta ARTEMIS_SEED_PASSWORD"));
                if (!result.Succeeded) throw new InvalidOperationException("Comprueba la contraseña inicial y el usuario de demostración.");
            }
            if (!await _userManager.IsInRoleAsync(user, role))
            {
                var membership = await _userManager.AddToRoleAsync(user, role);
                if (!membership.Succeeded) throw new InvalidOperationException("No se pudo asignar el rol.");
            }
            if (!user.EmailConfirmed && !user.Activo)
            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var url = Environment.GetEnvironmentVariable("ARTEMIS_WEB_URL") ?? "http://localhost:5180";
                var link = $"{url.TrimEnd('/')}/Account/Confirm?userId={Uri.EscapeDataString(user.Id)}&token={Uri.EscapeDataString(token)}";
                await _mail.SendAsync(email, "Activación local", $"<a href=\"{System.Net.WebUtility.HtmlEncode(link)}\">Activar cuenta</a><br>Token: {token}");
            }
        }
    }
}
