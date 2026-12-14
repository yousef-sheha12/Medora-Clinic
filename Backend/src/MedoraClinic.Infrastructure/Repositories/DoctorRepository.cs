using MedoraClinic.Application.Interfaces.IRepos;
using MedoraClinic.Domain.Entities;
using MedoraClinic.Domain.Enums;
using MedoraClinic.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MedoraClinic.Infrastructure.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly AppDbContext context;
        public DoctorRepository(AppDbContext context) => this.context = context;


        public async Task AddDoctorLocationAsync(DoctorLocation doctorLocation, CancellationToken cancellationToken = default)
        {
            await context.DoctorLocations.AddAsync(doctorLocation, cancellationToken);
        }

        public async Task<DoctorProfile?> GetDoctorByUserIdAsync(int userId, CancellationToken cancellationToken = default) =>
            await context.DoctorProfiles
            .Include(d => d.User)
            .Include(d => d.Speciality)
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        public async Task<Location?> GetLocationAsync(int locationId, CancellationToken cancellationToken = default) =>
            await context.Locations.FirstOrDefaultAsync(l => l.Id == locationId, cancellationToken);

        public async Task<List<DoctorLocation>> GetDoctorLocationsAsync(int doctorProfileId, CancellationToken cancellationToken = default) =>
            await context.DoctorLocations
            .AsNoTracking()
            .Include(d => d.Location)
            .Where(d => d.DoctorId == doctorProfileId)
            .ToListAsync(cancellationToken);

        public async Task<DoctorLocation?> GetDoctorLocationAsync(int doctorProfileId, int locationId, CancellationToken cancellationToken = default) =>
            await context.DoctorLocations.FirstOrDefaultAsync(link => link.DoctorId == doctorProfileId
                    && link.LocationId == locationId, cancellationToken);

        public async Task<bool> HasAvailabilityAtLocationAsync(int doctorProfileId, int locationId, CancellationToken cancellationToken = default) =>
            await context.Availabilities.AnyAsync(a =>
                a.LocationId == locationId
                && a.DoctorId == doctorProfileId
                && (a.Date >= DateTime.UtcNow.Date
                    || a.Appointments.Any(appointment =>
                        appointment.Status != AppointmentStatus.Cancelled
                        && appointment.Status != AppointmentStatus.Rejected)), cancellationToken);

        public void RemoveDoctorLocation(DoctorLocation doctorLocation)
        {
            context.DoctorLocations.Remove(doctorLocation);
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            context.SaveChangesAsync(cancellationToken);

        public async Task<bool> SpecialityExistsAsync(int specialityId, CancellationToken cancellationToken = default) =>
            await context.Specialties.AnyAsync(s => s.Id == specialityId, cancellationToken);

    }
}
