using MedoraClinic.Domain.Entities;

namespace MedoraClinic.Application.Interfaces.IRepos
{
    public interface IDoctorRepository
    {
        Task<DoctorProfile?> GetDoctorByUserIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<bool> SpecialityExistsAsync(int specialityId, CancellationToken cancellationToken = default);
        Task<Location?> GetLocationAsync(int locationId, CancellationToken cancellationToken = default);
        Task<List<DoctorLocation>> GetDoctorLocationsAsync(int doctorProfileId, CancellationToken cancellationToken = default);
        Task<DoctorLocation?> GetDoctorLocationAsync(int doctorProfileId, int locationId, CancellationToken cancellationToken = default);
        Task<bool> HasAvailabilityAtLocationAsync(int doctorProfileId, int locationId, CancellationToken cancellationToken = default);
        Task AddDoctorLocationAsync(DoctorLocation doctorLocation, CancellationToken cancellationToken = default);
        void RemoveDoctorLocation(DoctorLocation doctorLocation);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
