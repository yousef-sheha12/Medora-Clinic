using MedoraClinic.Application.Interfaces.IRepos;
using MedoraClinic.Domain.Entities;
using MedoraClinic.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MedoraClinic.Infrastructure.Repositories
{
    public class AvailabilityRepository : IAvailabilityRepository
    {
        private readonly AppDbContext context;
        public AvailabilityRepository(AppDbContext context) => this.context = context;



        public async Task AddAvailabilityAsync(Availability availability)
        {
            await context.Availabilities.AddAsync(availability);
        }

        public async Task<bool> AvailabilityWasBookedAsync(int doctorProfileId, int availabilityId) =>
            await context.Appointments.AnyAsync(appointment =>
                appointment.DoctorId == doctorProfileId
                && appointment.AvailabilityId == availabilityId);


        public async Task<List<Availability>> GetAvailabilitiesAsync(int doctorProfileId, DateTime? from, DateTime? to)
        {
            var query = context.Availabilities.AsNoTracking()
                .Include(slot => slot.Location)
                .Where(slot => slot.DoctorId == doctorProfileId);

            if (from.HasValue)
            {
                var fromDate = from.Value.Date;
                query = query.Where(slot => slot.Date >= fromDate);
            }

            if (to.HasValue)
            {
                var toDateExclusive = to.Value.Date.AddDays(1);
                query = query.Where(slot => slot.Date < toDateExclusive);
            }

            return await query
                .OrderBy(slot => slot.Date)
                .ThenBy(slot => slot.StartTime)
                .ToListAsync();
        }


        public async Task<Availability?> GetAvailabilityAsync(int doctorProfileId, int availabilityId) =>
            await context.Availabilities
            .Include(slot => slot.Location)
            .FirstOrDefaultAsync(a => a.Id == availabilityId && a.DoctorId == doctorProfileId);


        public async Task<DoctorProfile?> GetDoctorByUserIdAsync(int userId) =>
            await context.DoctorProfiles.FirstOrDefaultAsync(d => d.UserId == userId);


        public async Task<bool> HasAvailabilityConflictAsync(int doctorProfileId, DateTime date, TimeSpan startTime, TimeSpan endTime, int? excludeAvailabilityId = null) =>
            await context.Availabilities
            .AnyAsync(slot => slot.DoctorId == doctorProfileId
                && slot.Date.Date == date.Date
                && startTime < slot.EndTime
                && endTime > slot.StartTime
                && (excludeAvailabilityId == null || slot.Id != excludeAvailabilityId.Value));


        public async Task<bool> IsLocationLinkedToDoctorAsync(int doctorProfileId, int locationId) =>
            await context.DoctorLocations
            .AnyAsync(d => d.DoctorId == doctorProfileId && d.LocationId == locationId);


        public void RemoveAvailability(Availability availability)
        {
            context.Availabilities.Remove(availability);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await context.SaveChangesAsync();
        }
    }
}
