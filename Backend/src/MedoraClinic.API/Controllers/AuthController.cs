using MedoraClinic.API.Extensions;
using MedoraClinic.Application.DTOs.Auth;
using MedoraClinic.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MedoraClinic.API.Controllers
{
    [ResponseCache(NoStore = true)]
    [AllowAnonymous]
    [ApiController]
    [Route("api/Auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService service;
        public AuthController(IAuthService service) => this.service = service;


        [EnableRateLimiting("auth")]
        [HttpPost("register/patient")]
        public async Task<IActionResult> RegisterPatient(
            [FromBody] RegisterPatientDto dto,
            CancellationToken cancellationToken)
        {
            var response = await service.RegisterPatientAsync(dto, cancellationToken);
            return this.ToActionResult(response);
        }

        [EnableRateLimiting("auth")]
        [HttpPost("register/doctor")]
        public async Task<IActionResult> RegisterDoctor(
            [FromBody] RegisterDoctorDto dto,
            CancellationToken cancellationToken)
        {
            var response = await service.RegisterDoctorAsync(dto, cancellationToken);
            return this.ToActionResult(response);
        }

        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail(
            [FromBody] VerifyEmailRequest request,
            CancellationToken cancellationToken)
        {
            var response = await service.VerifyEmailAsync(request, cancellationToken);
            return this.ToActionResult(response);
        }

        [EnableRateLimiting("auth")]
        [HttpPost("resend-verification")]
        public async Task<IActionResult> ResendVerification(
            [FromBody] ResendVerificationRequest request,
            CancellationToken cancellationToken)
        {
            var response = await service.ResendVerificationAsync(request, cancellationToken);
            return this.ToActionResult(response);
        }

        [EnableRateLimiting("auth")]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request,
            CancellationToken cancellationToken)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var userAgent = Request.Headers.UserAgent.ToString();

            var response = await service.LoginAsync(request, ipAddress, userAgent, cancellationToken);
            return this.ToActionResult(response);
        }

        [EnableRateLimiting("auth")]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(
            [FromBody] RefreshTokenRequest request,
            CancellationToken cancellationToken)
        {
            var response = await service.RefreshAsync(request, cancellationToken);
            return this.ToActionResult(response);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(
            [FromBody] RefreshTokenRequest request,
            CancellationToken cancellationToken)
        {
            var response = await service.LogoutAsync(request, cancellationToken);
            return this.ToActionResult(response);
        }

        [EnableRateLimiting("auth")]
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(
            [FromBody] ForgotPasswordRequest request,
            CancellationToken cancellationToken)
        {
            var response = await service.ForgotPasswordAsync(request, cancellationToken);
            return this.ToActionResult(response);
        }

        [EnableRateLimiting("auth")]
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(
            [FromBody] ResetPasswordRequest request,
            CancellationToken cancellationToken)
        {
            var response = await service.ResetPasswordAsync(request, cancellationToken);
            return this.ToActionResult(response);
        }

    }
}
