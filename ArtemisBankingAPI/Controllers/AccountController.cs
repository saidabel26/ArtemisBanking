using ArtemisBanking.Infrastructure.Identity.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArtemisBankingAPI.Controllers
{
    [Route("account")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly AccountServiceForWebAPI _svc;
        public AccountController(AccountServiceForWebAPI svc) { _svc = svc; }

        public record LoginRequest(string userName, string password);
        public record LoginResponse(string Jwt);
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.userName) || string.IsNullOrWhiteSpace(req.password)) return BadRequest("Faltan parámetros");
            var (ok, error, jwt) = await _svc.LoginAsync(req.userName, req.password);
            if (!ok) return Unauthorized(error);
            return Ok(new LoginResponse(jwt!));
        }

        public record ConfirmRequest(string token);

        [HttpPost("confirm")]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmAnonymous([FromBody] ConfirmRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.token)) return BadRequest("Faltan parámetros");
            
            // El token debe contener información del userId embebida o debemos extraerlo
            // En Identity, los tokens de confirmación están asociados al usuario
            // Necesitamos buscar el usuario por el token
            var (ok, error) = await _svc.ConfirmAccountByTokenAsync(req.token);
            if (!ok) return BadRequest(error);
            return NoContent();
        }

        public record GetResetTokenRequest(string userName);
        [HttpPost("get-reset-token")]
        [Authorize]
        public async Task<IActionResult> GetResetToken([FromBody] GetResetTokenRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.userName)) return BadRequest("Faltan parámetros");
            var (ok, error) = await _svc.SendResetTokenAsync(req.userName);
            if (!ok) return BadRequest(error);
            return NoContent();
        }

        public record ResetPasswordRequest(string userId, string token, string password, string confirmPassword);
        [HttpPost("reset-password")]
        [Authorize]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.userId) || string.IsNullOrWhiteSpace(req.token) || string.IsNullOrWhiteSpace(req.password) || string.IsNullOrWhiteSpace(req.confirmPassword))
                return BadRequest("Faltan parámetros");
            var (ok, error) = await _svc.ResetPasswordAsync(req.userId, req.token, req.password, req.confirmPassword);
            if (!ok) return BadRequest(error);
            return NoContent();
        }
    }
}
