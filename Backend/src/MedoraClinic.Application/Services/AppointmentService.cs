using MedoraClinic.Application.Common;
using MedoraClinic.Application.DTOs.Doctor;
using MedoraClinic.Application.Interfaces.IRepos;
using MedoraClinic.Application.Interfaces.IServices;
using MedoraClinic.Domain.Entities;
using MedoraClinic.Domain.Enums;
using System.Linq;
using System.Threading;

namespace MedoraClinic.Application.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository repo;
        public AppointmentService(IAppointmentRepository repo) => this.repo = repo;


        public Task<ApiResponse<DoctorScheduleResponse>> AcceptAsync(int userId, int appointmentId, CancellationToken cancellationToken = default) =>
             ChangeStatusAsync(
               userId,
               appointmentId,
               AppointmentStatus.Pending,
               AppointmentStatus.Confirmed,
               notes: null,
               "تم قبول الموعد.",
               cancellationToken);


        public Task<ApiResponse<DoctorScheduleResponse>> CancelAsync(int userId, int appointmentId, string? notes, CancellationToken cancellationToken = default) =>
            ChangeStatusAsync(
            userId,
            appointmentId,
            expectedStatus: null,
            AppointmentStatus.Cancelled,
            notes?.Trim(),
            "تم إلغاء الموعد.",
            cancellationToken);

        public Task<ApiResponse<DoctorScheduleResponse>> CompleteAsync(int userId, int appointmentId, string notes, CancellationToken cancellationToken = default) =>
            ChangeStatusAsync(
            userId,
            appointmentId,
            AppointmentStatus.Confirmed,
            AppointmentStatus.Completed,
            notes.Trim(),
            "تم إكمال الموعد.",
            cancellationToken);

        public async Task<ApiResponse<List<DoctorScheduleResponse>>> GetScheduleAsync(int userId, DateTime? from, DateTime? to, AppointmentStatus? status, CancellationToken cancellationToken = default)
        {
            var doctor = await repo.GetDoctorByUserIdAsync(userId, cancellationToken);
            if (doctor is null)
                return Fail<List<DoctorScheduleResponse>>(" الطبيب غير موجود", 404);

            var dateError = ValidateDateRange(from, to);
            if (dateError is not null)
                return Fail<List<DoctorScheduleResponse>>(dateError);

            var appointments = await repo.GetScheduleAsync(doctor.Id, from, to, status, cancellationToken);
            var items = appointments.Select(Map).ToList();

            return ApiResponse<List<DoctorScheduleResponse>>.Success(items, "تم جلب جدول الطبيب.");
        }

        public async Task<ApiResponse<List<DoctorCalendarDayResponse>>> GetCalendarAsync(int userId, DateTime? from, DateTime? to, AppointmentStatus? status, CancellationToken cancellationToken = default)
        {
            var schedule = await GetScheduleAsync(userId, from, to, status, cancellationToken);

            if (!schedule.Succeeded || schedule.Data is null)
            {
                return ApiResponse<List<DoctorCalendarDayResponse>>.Failure(schedule.Message, schedule.Errors, schedule.StatusCode);
            }

            var days = schedule.Data.
                GroupBy(item => item.Date.Date)
                .OrderBy(item => item.Key)
                .Select(group => new DoctorCalendarDayResponse(
                    group.Key, group.OrderBy(item => item.StartTime).ToList()))
                .ToList();

            return ApiResponse<List<DoctorCalendarDayResponse>>.Success(days, "تم جلب تقويم الطبيب.");
        }

        public async Task NotifyDoctorAppointmentEventAsync(int appointmentId, string message, CancellationToken cancellationToken = default)
        {
            var appointment = await repo.GetAppointmentForNotificationAsync(appointmentId, cancellationToken);
            if (appointment?.DoctorProfile?.User is null) return;

            await repo.AddNotificationAsync(new Notification
            {
                UserId = appointment.DoctorProfile.UserId,
                AppointmentId = appointment.Id,
                Message = message,
                Type = NotificationType.InApp,
                Status = NotificationStatus.Pending,
                IsRead = false,
                SentAt = DateTime.UtcNow
            },
            cancellationToken);

            await repo.SaveChangesAsync(cancellationToken);
        }





        private async Task<ApiResponse<DoctorScheduleResponse>> ChangeStatusAsync(
             int userId,
             int appointmentId,
             AppointmentStatus? expectedStatus,
             AppointmentStatus newStatus,
             string? notes,
             string successMessage,
             CancellationToken cancellationToken)
        {
            var doctor = await repo.GetDoctorByUserIdAsync(userId, cancellationToken);

            if (doctor is null)
                return Fail<DoctorScheduleResponse>(" الطبيب غير موجود", 404);

            var appointment = await repo.GetAppointmentForDoctorAsync(doctor.Id, appointmentId, cancellationToken);

            if (appointment is null)
                return Fail<DoctorScheduleResponse>("الموعد غير موجود", 404);

            if (expectedStatus.HasValue && appointment.Status != expectedStatus.Value)
            {
                return Fail<DoctorScheduleResponse>(
                    $"لا يمكن تغيير حالة الموعد من {appointment.Status} إلى {newStatus}");
            }

            if (newStatus == AppointmentStatus.Cancelled && appointment.Status is not (
                    AppointmentStatus.Pending or AppointmentStatus.Confirmed))
            {
                return Fail<DoctorScheduleResponse>("لا يمكن إلغاء الموعد في حالته الحالية");
            }

            appointment.Status = newStatus;

            if (notes is not null) appointment.Notes = notes;

            if (newStatus == AppointmentStatus.Cancelled && appointment.Availability is not null)
            {
                appointment.Availability.IsBooked = false;
            }

            await repo.SaveChangesAsync(cancellationToken);

            var updated = await repo.GetScheduleAsync(
                doctor.Id,
                from: null,
                to: null,
                status: null,
                cancellationToken);

            var item = updated
                .Where(result => result.Id == appointmentId)
                .Select(Map)
                .Single();

            return ApiResponse<DoctorScheduleResponse>.Success(item, successMessage);
        }

        private static ApiResponse<T> Fail<T>(string message, int statusCode = 400)
        {
            return ApiResponse<T>.Failure(message, statusCode: statusCode);
        }


        private static DoctorScheduleResponse Map(Appointment appointment)
        {
            var patient = appointment.PatientProfile;
            var user = patient?.User;
            var slot = appointment.Availability;

            return new DoctorScheduleResponse(
                appointment.Id,
                appointment.Status,
                appointment.Notes,
                slot?.Date ?? default,
                slot?.StartTime ?? default,
                slot?.EndTime ?? default,
                appointment.AvailabilityId,
                user?.FullName ?? string.Empty,
                user?.Email ?? string.Empty,
                patient?.ContactNumber ?? string.Empty,
                slot?.LocationId ?? 0,
                slot?.Location?.Name ?? string.Empty);
        }

        private static string? ValidateDateRange(DateTime? from, DateTime? to)
        {
            if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            {
                return "تاريخ البداية يجب أن يكون قبل تاريخ النهاية.";
            }
            return null;
        }


    }
}
