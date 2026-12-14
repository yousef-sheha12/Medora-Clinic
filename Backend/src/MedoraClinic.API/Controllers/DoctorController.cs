using MedoraClinic.API.Extensions;
using MedoraClinic.Application.Common;
using MedoraClinic.Application.DTOs.Doctor;
using MedoraClinic.Application.Interfaces.IServices;
using MedoraClinic.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MedoraClinic.API.Controllers
{
    [Route("api/doctor")]
    [ApiController]
    [Authorize(Roles = "Doctor")]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService profileService;
        private readonly IAvailabilityService availabilityService;
        private readonly IAppointmentService appointmentService;

        public DoctorController(
            IDoctorService profileService,
            IAvailabilityService availabilityService,
            IAppointmentService appointmentService)
        {
            this.profileService = profileService;
            this.availabilityService = availabilityService;
            this.appointmentService = appointmentService;
        }

        private bool TryGetUserId(out int userId)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(userIdValue, out userId);
        }

        private IActionResult UnauthorizedResponse() =>
            this.ToActionResult(ApiResponse<object>.Failure(
                "يجب تسجيل الدخول اولا.",
                statusCode: StatusCodes.Status401Unauthorized));


        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResponse();

            var response = await profileService.GetMyProfileAsync(userId, cancellationToken);

            return this.ToActionResult(response);
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateMyProfile(
            [FromBody] UpdateDoctorProfileRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResponse();

            var response = await profileService.UpdateMyProfileAsync(userId, request, cancellationToken);

            return this.ToActionResult(response);
        }

        [HttpGet("locations")]
        public async Task<IActionResult> GetMyLocations(CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResponse();

            var response = await profileService.GetMyLocationsAsync(userId, cancellationToken);

            return this.ToActionResult(response);
        }

        [HttpPost("locations/{locationId:int}")]
        public async Task<IActionResult> AddLocation(int locationId, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResponse();

            var response = await profileService.AddLocationAsync(userId, locationId, cancellationToken);

            return this.ToActionResult(response);
        }

        [HttpDelete("locations/{locationId:int}")]
        public async Task<IActionResult> RemoveLocation(int locationId, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResponse();

            var response = await profileService.RemoveLocationAsync(userId, locationId, cancellationToken);

            return this.ToActionResult(response);
        }


        [HttpGet("availability")]
        public async Task<IActionResult> GetAvailability(
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResponse();

            var response = await availabilityService.GetMineAsync(userId, from, to, cancellationToken);

            return this.ToActionResult(response);
        }

        [HttpPost("availability")]
        public async Task<IActionResult> CreateAvailability(
            [FromBody] CreateAvailabilityRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResponse();

            var response = await availabilityService.CreateAsync(userId, request, cancellationToken);

            return this.ToActionResult(response);
        }

        [HttpPut("availability/{availabilityId:int}")]
        public async Task<IActionResult> UpdateAvailability(
            int availabilityId,
            [FromBody] CreateAvailabilityRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResponse();

            var response = await availabilityService.UpdateAsync(userId, availabilityId, request, cancellationToken);

            return this.ToActionResult(response);
        }

        [HttpDelete("availability/{availabilityId:int}")]
        public async Task<IActionResult> DeleteAvailability(int availabilityId, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResponse();

            var response = await availabilityService.DeleteAsync(userId, availabilityId, cancellationToken);

            return this.ToActionResult(response);
        }


        [HttpGet("appointments")]
        public async Task<IActionResult> GetSchedule(
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to,
            [FromQuery] AppointmentStatus? status,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResponse();

            var response = await appointmentService.GetScheduleAsync(userId, from, to, status, cancellationToken);

            return this.ToActionResult(response);
        }

        [HttpGet("appointments/calendar")]
        public async Task<IActionResult> GetCalendar(
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to,
            [FromQuery] AppointmentStatus? status,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResponse();

            var response = await appointmentService.GetCalendarAsync(userId, from, to, status, cancellationToken);

            return this.ToActionResult(response);
        }

        [HttpPost("appointments/{appointmentId:int}/accept")]
        public async Task<IActionResult> AcceptAppointment(int appointmentId, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResponse();

            var response = await appointmentService.AcceptAsync(userId, appointmentId, cancellationToken);

            return this.ToActionResult(response);
        }

        [HttpPost("appointments/{appointmentId:int}/complete")]
        public async Task<IActionResult> CompleteAppointment(
            int appointmentId,
            [FromBody] CompleteAppointmentRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResponse();

            var response = await appointmentService.CompleteAsync(userId, appointmentId, request.Notes, cancellationToken);

            return this.ToActionResult(response);
        }

        [HttpPost("appointments/{appointmentId:int}/cancel")]
        public async Task<IActionResult> CancelAppointment(
            int appointmentId,
            [FromBody] CancelAppointmentRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResponse();

            var response = await appointmentService.CancelAsync(userId, appointmentId, request.Notes, cancellationToken);

            return this.ToActionResult(response);
        }
    }
}
