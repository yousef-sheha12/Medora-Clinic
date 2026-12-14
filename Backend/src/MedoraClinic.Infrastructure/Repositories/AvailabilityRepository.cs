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



        public async Task AddAvailabilityAsync(Availability availability, CancellationToken cancellationToken = default)
        {
            await context.Availabilities.AddAsync(availability, cancellationToken);
        }

        public async Task<bool> AvailabilityWasBookedAsync(int doctorProfileId, int availabilityId, CancellationToken cancellationToken = default) =>
            await context.Appointments.AnyAsync(appointment =>
                appointment.DoctorId == doctorProfileId
                && appointment.AvailabilityId == availabilityId, cancellationToken);


        public async Task<List<Availability>> GetAvailabilitiesAsync(int doctorProfileId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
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
                .ToListAsync(cancellationToken);
        }


        public async Task<Availability?> GetAvailabilityAsync(int doctorProfileId, int availabilityId, CancellationToken cancellationToken = default) =>
            await context.Availabilities
            .Include(slot => slot.Location)
            .FirstOrDefaultAsync(a => a.Id == availabilityId && a.DoctorId == doctorProfileId, cancellationToken);


        public async Task<DoctorProfile?> GetDoctorByUserIdAsync(int userId, CancellationToken cancellationToken = default) =>
            await context.DoctorProfiles.FirstOrDefaultAsync(d => d.UserId == userId, cancellationToken);


        public async Task<bool> HasAvailabilityConflictAsync(int doctorProfileId, DateTime date, TimeSpan startTime, TimeSpan endTime, int? excludeAvailabilityId = null, CancellationToken cancellationToken = default) =>
            await context.Availabilities
            .AnyAsync(slot => slot.DoctorId == doctorProfileId
                && slot.Date.Date == date.Date
                && startTime < slot.EndTime
                && endTime > slot.StartTime
                && (excludeAvailabilityId == null || slot.Id != excludeAvailabilityId.Value), cancellationToken);


        public async Task<bool> IsLocationLinkedToDoctorAsync(int doctorProfileId, int locationId, CancellationToken cancellationToken = default) =>
            await context.DoctorLocations
            .AnyAsync(d => d.DoctorId == doctorProfileId && d.LocationId == locationId, cancellationToken);


        public void RemoveAvailability(Availability availability)
        {
            context.Availabilities.Remove(availability);
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await context.SaveChangesAsync(cancellationToken);
        }
    }
}
