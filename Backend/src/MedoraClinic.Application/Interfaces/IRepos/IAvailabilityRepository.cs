using MedoraClinic.Domain.Entities;

namespace MedoraClinic.Application.Interfaces.IRepos
{
    public interface IAvailabilityRepository
    {
        Task<DoctorProfile?> GetDoctorByUserIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<bool> IsLocationLinkedToDoctorAsync(int doctorProfileId, int locationId, CancellationToken cancellationToken = default);
        Task<bool> HasAvailabilityConflictAsync(int doctorProfileId, DateTime date, TimeSpan startTime, TimeSpan endTime, int? excludeAvailabilityId = null, CancellationToken cancellationToken = default);
        Task<Availability?> GetAvailabilityAsync(int doctorProfileId, int availabilityId, CancellationToken cancellationToken = default);
        Task<bool> AvailabilityWasBookedAsync(int doctorProfileId, int availabilityId, CancellationToken cancellationToken = default);
        Task<List<Availability>> GetAvailabilitiesAsync(int doctorProfileId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default);
        Task AddAvailabilityAsync(Availability availability, CancellationToken cancellationToken = default);
        void RemoveAvailability(Availability availability);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
