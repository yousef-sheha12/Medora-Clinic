using MedoraClinic.Application.Interfaces.IRepos;
using MedoraClinic.Domain.Entities;
using MedoraClinic.Domain.Enums;
using MedoraClinic.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MedoraClinic.Infrastructure.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly AppDbContext context;
        public AppointmentRepository(AppDbContext context) => this.context = context;




        public async Task AddNotificationAsync(Notification notification)
        {
            await context.Notifications.AddAsync(notification);
        }

        public async Task<Appointment?> GetAppointmentForDoctorAsync(int doctorProfileId, int appointmentId) =>
            await context.Appointments
            .Include(a => a.Availability)
            .FirstOrDefaultAsync(a => a.DoctorId == doctorProfileId && a.Id == appointmentId);


        public async Task<Appointment?> GetAppointmentForNotificationAsync(int appointmentId) =>
            await context.Appointments
            .Include(a => a.DoctorProfile)!
                .ThenInclude(a => a!.User)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);


        public async Task<DoctorProfile?> GetDoctorByUserIdAsync(int userId) =>
            await context.DoctorProfiles.FirstOrDefaultAsync(a => a.UserId == userId);


        public async Task<List<Appointment>> GetScheduleAsync(int doctorProfileId, DateTime? from, DateTime? to, AppointmentStatus? status)
        {
            var query = context.Appointments.AsNoTracking()
            .Include(appointment => appointment.PatientProfile)!
                .ThenInclude(patient => patient!.User)
            .Include(appointment => appointment.Availability)!
                .ThenInclude(slot => slot!.Location)
            .Where(appointment => appointment.DoctorId == doctorProfileId);

            if (from.HasValue)
            {
                var fromDate = from.Value.Date;
                query = query.Where(appointment => appointment.Availability!.Date >= fromDate);
            }

            if (to.HasValue)
            {
                var toDateExclusive = to.Value.Date.AddDays(1);
                query = query.Where(appointment => appointment.Availability!.Date < toDateExclusive);
            }

            if (status.HasValue)
            {
                query = query.Where(appointment => appointment.Status == status.Value);
            }

            return await query
            .OrderBy(appointment => appointment.Availability!.Date)
            .ThenBy(appointment => appointment.Availability!.StartTime)
            .ToListAsync();
        }          


        public async Task<int> SaveChangesAsync()
        {
            return await context.SaveChangesAsync();
        }
    }
}
