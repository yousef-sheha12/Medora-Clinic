using MedoraClinic.Application.Common;
using MedoraClinic.Application.DTOs.Doctor;

namespace MedoraClinic.Application.Interfaces.IServices
{
    public interface IAvailabilityService
    {
        Task<ApiResponse<AvailabilityResponse>> CreateAsync(int userId, CreateAvailabilityRequest request);
        Task<ApiResponse<AvailabilityResponse>> UpdateAsync(int userId, int availabilityId, CreateAvailabilityRequest request);
        Task<ApiResponse<object>> DeleteAsync(int userId, int availabilityId);
        Task<ApiResponse<List<AvailabilityResponse>>> GetMineAsync(int userId, DateTime? from, DateTime? to);
    }
}
