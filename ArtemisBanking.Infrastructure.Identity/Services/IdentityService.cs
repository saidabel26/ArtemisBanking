using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Dtos.Common;
using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces;
using ArtemisBanking.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace ArtemisBanking.Infrastructure.Identity.Services
{
    internal class IdentityService : IIdentityService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IAccountService _accounts;
        private readonly ICommerceService _commerces;
        private readonly ICommerceRepository _commerceRepo;
        private readonly ISavingsAccountRepository _savingsRepo;
        private readonly IEmailService _email;
        private readonly IRiskAssessmentService _risk; // Agregado para calcular deuda

        public IdentityService(UserManager<AppUser> userManager, IAccountService accounts, ICommerceService commerces, ICommerceRepository commerceRepo, ISavingsAccountRepository savingsRepo, IEmailService email, IRiskAssessmentService risk)
        { _userManager = userManager; _accounts = accounts; _commerces = commerces; _commerceRepo = commerceRepo; _savingsRepo = savingsRepo; _email = email; _risk = risk; }

        public async Task<PagedResultDto<UserResponseDto>> GetUsersAsync(int page, int size, string? role, string? cedula = null)
        {
            page = page < 1 ? 1 : page; size = size < 1 ? 20 : size > 200 ? 200 : size;
            var users = _userManager.Users.AsQueryable();
            if (!string.IsNullOrWhiteSpace(role))
            {
                var roleUsers = await _userManager.GetUsersInRoleAsync(role);
                users = roleUsers.AsQueryable();
            }
            else
            {
                // Excluir usuarios de comercio por defecto
                var commerceUsers = await _userManager.GetUsersInRoleAsync("Commerce");
                var commerceIds = commerceUsers.Select(u => u.Id).ToHashSet();
                users = users.Where(u => !commerceIds.Contains(u.Id));
            }
            if (!string.IsNullOrWhiteSpace(cedula)) users = users.Where(u => u.Cedula.Contains(cedula));
            users = users.OrderByDescending(u => u.CreatedAt).ThenBy(u => u.Id);
            var total = users.Count();
            var items = users.Skip((page - 1) * size).Take(size).ToList();
            var mapped = new List<UserResponseDto>();

            foreach (var u in items)
            {
                var debt = await _risk.GetClientTotalDebtAsync(u.Id);
                mapped.Add(new UserResponseDto
                {
                    Id = u.Id,
                    UserName = u.UserName ?? string.Empty,
                    Email = u.Email ?? string.Empty,
                    FirstName = u.Nombre,
                    LastName = u.Apellido,
                    Cedula = u.Cedula,
                    Active = u.Activo,
                    Roles = (await _userManager.GetRolesAsync(u)).ToArray(),
                    TotalDebt = debt
                });
            }

            return new PagedResultDto<UserResponseDto>(page, size, total, mapped);
        }

        public async Task<Dictionary<string, string>> GetNamesAsync(IEnumerable<string> ids)
        {
            var keys = ids.Distinct().ToArray();
            return await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToDictionaryAsync(
                _userManager.Users.Where(user => keys.Contains(user.Id)).Select(user => new {user.Id, user.Nombre, user.Apellido}),
                user => user.Id, user => $"{user.Nombre} {user.Apellido}");
        }

        public async Task<(int Active, int Inactive)> CountClientsAsync()
        {
            var clients = await _userManager.GetUsersInRoleAsync("Client");
            var active = clients.Count(x => x.Activo);
            return (active, clients.Count - active);
        }

        public async Task<UserResponseDto?> GetByIdAsync(string id)
        {
            var u = await _userManager.FindByIdAsync(id);
            if (u == null) return null;
            var roles = (await _userManager.GetRolesAsync(u)).ToArray();
            var debt = await _risk.GetClientTotalDebtAsync(id);
            return new UserResponseDto
            {
                Id = u.Id,
                UserName = u.UserName ?? string.Empty,
                Email = u.Email ?? string.Empty,
                FirstName = u.Nombre,
                LastName = u.Apellido,
                Cedula = u.Cedula,
                Active = u.Activo,
                Roles = roles,
                TotalDebt = debt
            };
        }

        public Task<string?> GetUserIdByCedulaAsync(string cedula)
        {
            var user = _userManager.Users.FirstOrDefault(u => u.Cedula == cedula);
            return Task.FromResult(user?.Id);
        }

        public async Task<UserResponseDto> CreateAsync(UserCreateRequestDto req)
        {
            if (req.Role is not ("Client" or "Teller" or "Admin" or "Commerce") ||
                string.IsNullOrWhiteSpace(req.FirstName) || string.IsNullOrWhiteSpace(req.LastName) ||
                string.IsNullOrWhiteSpace(req.Cedula) || !System.Net.Mail.MailAddress.TryCreate(req.Email, out _))
                throw new InvalidOperationException("Datos de usuario no válidos.");
            if (req.InitialAmount is < 0 || (req.InitialAmount is decimal initial && decimal.Round(initial, 2) != initial))
                throw new InvalidOperationException("Monto inicial inválido.");
            if (_userManager.Users.Any(x => x.Cedula == req.Cedula))
                throw new InvalidOperationException("La cédula ya está registrada.");
            if (req.Role == "Commerce" && !string.IsNullOrWhiteSpace(req.CommerceId))
            {
                if (!Guid.TryParse(req.CommerceId, out var commerceId) ||
                    await _commerceRepo.GetByIdAsync(commerceId) is not { UsuarioComercioId: null or "" })
                    throw new InvalidOperationException("Comercio no disponible.");
            }
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(req.UserName) || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Role))
                throw new InvalidOperationException("Datos faltantes");
            if (!string.IsNullOrWhiteSpace(req.Password) && req.Password != req.ConfirmPassword)
                throw new InvalidOperationException("Las contraseñas no coinciden");

            if (await _userManager.FindByNameAsync(req.UserName) != null)
                throw new InvalidOperationException("El usuario ya existe");
            if (await _userManager.FindByEmailAsync(req.Email) != null)
                throw new InvalidOperationException("El correo ya existe");

            var user = new AppUser
            {
                UserName = req.UserName,
                Email = req.Email,
                Nombre = req.FirstName,
                Apellido = req.LastName,
                Cedula = req.Cedula,
                EmailConfirmed = false,
                Activo = false
            };
            var password = string.IsNullOrWhiteSpace(req.Password) ? throw new InvalidOperationException("Contraseña obligatoria") : req.Password;
            var res = await _userManager.CreateAsync(user, password);
            if (!res.Succeeded) throw new InvalidOperationException(string.Join(";", res.Errors.Select(e => e.Description)));
            await _userManager.AddToRoleAsync(user, req.Role);

            // Asociar a comercio existente por CommerceId
            if (req.Role == "Commerce" && !string.IsNullOrWhiteSpace(req.CommerceId))
            {
                var commerce = await _commerceRepo.GetByIdAsync(Guid.Parse(req.CommerceId));
                if (commerce == null) throw new InvalidOperationException("Comercio no encontrado");
                if (!string.IsNullOrWhiteSpace(commerce.UsuarioComercioId)) throw new InvalidOperationException("El comercio ya tiene usuario asociado");
                commerce.UsuarioComercioId = user.Id;
                await _commerceRepo.UpdateAsync(commerce);
            }
            // Registrar comercio nuevo opcionalmente
            else if (req.Role == "Commerce" && !string.IsNullOrWhiteSpace(req.CommerceName))
            {
                _ = await _commerces.RegisterCommerceAsync(req.CommerceName!, req.CommerceLogoUrl ?? string.Empty, req.CommerceLogoUrl ?? string.Empty, user.Id);
            }

            // Crear cuenta principal y aplicar monto inicial
            if (req.Role is "Client" or "Commerce")
            {
                await _accounts.CreateAccountAsync(user.Id, true, req.InitialAmount ?? 0);
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var link = $"{req.BaseUrl?.TrimEnd('/')}/Account/Confirm?userId={Uri.EscapeDataString(user.Id)}&token={Uri.EscapeDataString(token)}";
            var body = string.IsNullOrWhiteSpace(req.BaseUrl)
                ? $"Su token de activación es: {token}"
                : $"Para activar su cuenta haga clic en: {link}\n\nSi no puede hacer clic, copie y pegue el enlace en su navegador.";
            await _email.SendAsync(user.Email!, "Activación de cuenta", body);

            var roles = (await _userManager.GetRolesAsync(user)).ToArray();
            return new UserResponseDto
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                FirstName = user.Nombre,
                LastName = user.Apellido,
                Cedula = user.Cedula,
                Active = user.Activo,
                Roles = roles
            };
        }

        public async Task UpdateAsync(string id, UserUpdateRequestDto req)
        {
            var u = await _userManager.FindByIdAsync(id) ?? throw new KeyNotFoundException("Usuario no encontrado");
            u.Email = req.Email; u.Nombre = req.FirstName; u.Apellido = req.LastName; u.Cedula = req.Cedula; u.Activo = req.Active;
            if (req.Active) u.EmailConfirmed = true; // activar también confirma correo para acceso al WebApp
            var res = await _userManager.UpdateAsync(u);
            if (!res.Succeeded) throw new InvalidOperationException(string.Join(";", res.Errors.Select(e => e.Description)));

            if (req.AdditionalAmount.HasValue && req.AdditionalAmount.Value > 0)
            {
                var roles = await _userManager.GetRolesAsync(u);
                if (roles.Contains("Client"))
                {
                    var accounts = await _savingsRepo.GetByUserAsync(u.Id);
                    var principal = accounts.FirstOrDefault(a => a.TipoCuenta == Core.Domain.Common.Enums.AccountType.Principal && a.Estado == Core.Domain.Common.Enums.AccountStatus.Activa);
                    if (principal != null)
                    {
                        await _accounts.DepositAsync(principal.NumeroCuenta, req.AdditionalAmount.Value);
                    }
                }
            }
        }

        public async Task ChangeStatusAsync(string id, bool active)
        {
            var u = await _userManager.FindByIdAsync(id) ?? throw new KeyNotFoundException("Usuario no encontrado");
            u.Activo = active;
            if (active) u.EmailConfirmed = true; // al reactivar desde Admin, permitir login web
            var res = await _userManager.UpdateAsync(u);
            if (!res.Succeeded) throw new InvalidOperationException(string.Join(";", res.Errors.Select(e => e.Description)));
        }

        public async Task HandleCommerceStatusChangeAsync(string? commerceUserId, bool enabled)
        {
            if (string.IsNullOrWhiteSpace(commerceUserId)) return;
            var user = await _userManager.FindByIdAsync(commerceUserId);
            if (user == null) return;
            if (!enabled)
            {
                user.Activo = false;
                await _userManager.UpdateAsync(user);
            }
            // if enabled again, keep users inactive by requirement
        }

        public Task<string?> GetUserIdByUserNameAsync(string userName)
        {
            var user = _userManager.Users.FirstOrDefault(u => u.UserName == userName);
            return Task.FromResult(user?.Id);
        }
    }
}
