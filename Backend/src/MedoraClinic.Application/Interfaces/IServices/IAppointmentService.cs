using MedoraClinic.Application.Common;
using MedoraClinic.Application.DTOs.Doctor;
using MedoraClinic.Domain.Enums;

namespace MedoraClinic.Application.Interfaces.IServices
{
    public interface IAppointmentService
    {
        Task<ApiResponse<List<DoctorScheduleResponse>>> GetScheduleAsync(
            int userId, DateTime? from, DateTime? to, AppointmentStatus? status, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<DoctorCalendarDayResponse>>> GetCalendarAsync(
            int userId, DateTime? from, DateTime? to, AppointmentStatus? status, CancellationToken cancellationToken = default);
        Task<ApiResponse<DoctorScheduleResponse>> AcceptAsync(int userId, int appointmentId, CancellationToken cancellationToken = default);
        Task<ApiResponse<DoctorScheduleResponse>> CompleteAsync(int userId, int appointmentId, string notes, CancellationToken cancellationToken = default);
        Task<ApiResponse<DoctorScheduleResponse>> CancelAsync(int userId, int appointmentId, string? notes, CancellationToken cancellationToken = default);
        Task NotifyDoctorAppointmentEventAsync(int appointmentId, string message, CancellationToken cancellationToken = default);
    }
}
