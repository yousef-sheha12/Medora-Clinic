using MedoraClinic.Domain.Entities;
using MedoraClinic.Domain.Enums;

namespace MedoraClinic.Application.Interfaces.IRepos
{
    public interface IAppointmentRepository
    {
        Task<DoctorProfile?> GetDoctorByUserIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<List<Appointment>> GetScheduleAsync(int doctorProfileId, DateTime? from, DateTime? to, AppointmentStatus? status, CancellationToken cancellationToken = default);
        Task<Appointment?> GetAppointmentForDoctorAsync(int doctorProfileId, int appointmentId, CancellationToken cancellationToken = default);
        Task<Appointment?> GetAppointmentForNotificationAsync(int appointmentId, CancellationToken cancellationToken = default);
        Task AddNotificationAsync(Notification notification, CancellationToken cancellationToken = default);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
