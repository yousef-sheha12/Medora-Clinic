using MedoraClinic.Domain.Entities;

namespace MedoraClinic.Application.Interfaces.IRepos
{
    public interface IDoctorRepository
    {
        Task<DoctorProfile?> GetDoctorByUserIdAsync(int  userId);
        Task<bool> SpecialityExistsAsync(int specialityId);
        Task<Location?> GetLocationAsync(int locationId);
        Task<List<DoctorLocation>> GetDoctorLocationsAsync(int doctorProfileId);
        Task<DoctorLocation?> GetDoctorLocationAsync(int doctorProfileId,int locationId);
        Task<bool> HasAvailabilityAtLocationAsync(int doctorProfileId, int locationId);
        Task AddDoctorLocationAsync(DoctorLocation doctorLocation);
        void RemoveDoctorLocation(DoctorLocation doctorLocation);
        Task<int> SaveChangesAsync();
    }
}
