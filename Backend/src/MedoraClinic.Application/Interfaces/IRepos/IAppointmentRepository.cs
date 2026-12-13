using MedoraClinic.Domain.Entities;
using MedoraClinic.Domain.Enums;

namespace MedoraClinic.Application.Interfaces.IRepos
{
    public interface IAppointmentRepository
    {
        Task<DoctorProfile?> GetDoctorByUserIdAsync(int userId);
        Task<List<Appointment>> GetScheduleAsync(int doctorProfileId, DateTime? from, DateTime? to, AppointmentStatus? status);
        Task<Appointment?> GetAppointmentForDoctorAsync(int doctorProfileId, int appointmentId);
        Task<Appointment?> GetAppointmentForNotificationAsync(int appointmentId);
        Task AddNotificationAsync(Notification notification);
        Task<int> SaveChangesAsync();
    }
}
