using MedoraClinic.Application.Common;
using MedoraClinic.Application.DTOs.Doctor;

namespace MedoraClinic.Application.Interfaces.IServices
{
    public interface IDoctorService
    {
        Task<ApiResponse<DoctorProfileResponse>> GetMyProfileAsync(int userId, CancellationToken cancellationToken = default);
        Task<ApiResponse<DoctorProfileResponse>> UpdateMyProfileAsync(int userId, UpdateDoctorProfileRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<ICollection<DoctorLocationResponse>>> GetMyLocationsAsync(int userId, CancellationToken cancellationToken = default);
        Task<ApiResponse<object>> AddLocationAsync(int userId, int locationId, CancellationToken cancellationToken = default);
        Task<ApiResponse<object>> RemoveLocationAsync(int userId, int locationId, CancellationToken cancellationToken = default);
    }
}
