using MedoraClinic.Application.Common;
using MedoraClinic.Application.DTOs.Doctor;

namespace MedoraClinic.Application.Interfaces.IServices
{
    public interface IDoctorService
    {
        Task<ApiResponse<DoctorProfileResponse>> GetMyProfileAsync(int userId);
        Task<ApiResponse<DoctorProfileResponse>> UpdateMyProfileAsync(int userId, UpdateDoctorProfileRequest request);
        Task<ApiResponse<ICollection<DoctorLocationResponse>>> GetMyLocationsAsync(int userId);
        Task<ApiResponse<object>> AddLocationAsync(int userId,int locationId);
        Task<ApiResponse<object>> RemoveLocationAsync(int userId, int locationId);
    }
}
