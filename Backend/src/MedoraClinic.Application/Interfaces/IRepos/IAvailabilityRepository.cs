using MedoraClinic.Domain.Entities;

namespace MedoraClinic.Application.Interfaces.IRepos
{
    public interface IAvailabilityRepository
    {
        Task<DoctorProfile?> GetDoctorByUserIdAsync(int userId);
        Task<bool> IsLocationLinkedToDoctorAsync(int doctorProfileId, int locationId);
        Task<bool> HasAvailabilityConflictAsync(int doctorProfileId, DateTime date, TimeSpan startTime, TimeSpan endTime, int? excludeAvailabilityId = null);
        Task<Availability?> GetAvailabilityAsync(int doctorProfileId, int availabilityId);
        Task<bool> AvailabilityWasBookedAsync(int doctorProfileId, int availabilityId);
        Task<List<Availability>> GetAvailabilitiesAsync(int doctorProfileId, DateTime? from, DateTime? to);
        Task AddAvailabilityAsync(Availability availability);
        void RemoveAvailability(Availability availability);
        Task<int> SaveChangesAsync();
    }
}
