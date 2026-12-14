using MedoraClinic.Application.Common;
using MedoraClinic.Application.DTOs.Doctor;
using MedoraClinic.Application.Interfaces.IRepos;
using MedoraClinic.Application.Interfaces.IServices;
using MedoraClinic.Domain.Entities;

namespace MedoraClinic.Application.Services
{
    public class AvailabilityService : IAvailabilityService
    {
        private readonly IAvailabilityRepository repo;
        public AvailabilityService(IAvailabilityRepository repo) => this.repo = repo;



        public async Task<ApiResponse<AvailabilityResponse>> CreateAsync(int userId, CreateAvailabilityRequest request, CancellationToken cancellationToken = default)
        {
            var doctor = await repo.GetDoctorByUserIdAsync(userId, cancellationToken);
            if (doctor is null)
                return Fail<AvailabilityResponse>("الطبيب غير موجود", 404);

            var validation = await ValidateSlotAsync(doctor.Id, request, excludeId: null, cancellationToken);
            if (validation is not null) return validation;

            var slot = new Availability
            {
                DoctorId = doctor.Id,
                LocationId = request.LocationId,
                Date = request.Date.Date,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                IsBooked = false
            };

            await repo.AddAvailabilityAsync(slot, cancellationToken);
            await repo.SaveChangesAsync(cancellationToken);

            var savedSlot = await repo.GetAvailabilityAsync(doctor.Id, slot.Id, cancellationToken);

            return ApiResponse<AvailabilityResponse>.Success(Map(savedSlot!), "تم إنشاء الموعد", 201);
        }

        public async Task<ApiResponse<object>> DeleteAsync(int userId, int availabilityId, CancellationToken cancellationToken = default)
        {
            var doctor = await repo.GetDoctorByUserIdAsync(userId, cancellationToken);
            if (doctor is null)
                return Fail<object>("الطبيب غير موجود", 404);

            var slot = await repo.GetAvailabilityAsync(doctor.Id, availabilityId, cancellationToken);
            if (slot is null)
                return Fail<object>("هذا الموعد غير موجود", 404);

            if (await repo.AvailabilityWasBookedAsync(doctor.Id, availabilityId, cancellationToken))
            {
                return Fail<object>("لا يمكن حذف موعد إتاحة تم حجزه من قبل");
            }

            repo.RemoveAvailability(slot);
            await repo.SaveChangesAsync(cancellationToken);

            return ApiResponse<object>.Success(message: "تم حذف موعد الإتاحة");
        }

        public async Task<ApiResponse<List<AvailabilityResponse>>> GetMineAsync(int userId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
        {
            var doctor = await repo.GetDoctorByUserIdAsync(userId, cancellationToken);
            if (doctor is null)
                return Fail<List<AvailabilityResponse>>("ملف الطبيب غير موجود", 404);

            if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            {
                return Fail<List<AvailabilityResponse>>("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");
            }

            var slots = await repo.GetAvailabilitiesAsync(doctor.Id, from, to, cancellationToken);

            var response = slots.Select(Map).ToList();
            return ApiResponse<List<AvailabilityResponse>>.Success(response, "تم جلب مواعيد الإتاحة");
        }

        public async Task<ApiResponse<AvailabilityResponse>> UpdateAsync(int userId, int availabilityId, CreateAvailabilityRequest request, CancellationToken cancellationToken = default)
        {
            var doctor = await repo.GetDoctorByUserIdAsync(userId, cancellationToken);
            if (doctor is null)
                return Fail<AvailabilityResponse>("الطبيب غير موجود", 404);

            var slot = await repo.GetAvailabilityAsync(doctor.Id, availabilityId, cancellationToken);
            if (slot is null)
                return Fail<AvailabilityResponse>("هذا الموعد غير موجود", 404);

            if (await repo.AvailabilityWasBookedAsync(doctor.Id, availabilityId, cancellationToken))
                return Fail<AvailabilityResponse>("لا يمكن تعديل موعد إتاحة تم حجزه من قبل");

            var validation = await ValidateSlotAsync(doctor.Id, request, availabilityId, cancellationToken);
            if (validation is not null) return validation;

            slot.Date = request.Date.Date;
            slot.StartTime = request.StartTime;
            slot.EndTime = request.EndTime;
            slot.LocationId = request.LocationId;

            await repo.SaveChangesAsync(cancellationToken);

            var updatedSlot = await repo.GetAvailabilityAsync(doctor.Id, availabilityId, cancellationToken);

            return ApiResponse<AvailabilityResponse>.Success(Map(updatedSlot!), "تم تحديث موعد الإتاحة");
        }


        private async Task<ApiResponse<AvailabilityResponse>?> ValidateSlotAsync(int doctorProfileId, CreateAvailabilityRequest request, int? excludeId, CancellationToken cancellationToken)
        {
            if (request.Date.Date < DateTime.UtcNow.Date)
                return Fail<AvailabilityResponse>("لا يمكن إضافة موعد في تاريخ سابق");

            if (request.StartTime >= request.EndTime)
                return Fail<AvailabilityResponse>("وقت البداية يجب أن يكون قبل وقت النهاية");

            if (!await repo.IsLocationLinkedToDoctorAsync(doctorProfileId, request.LocationId, cancellationToken))
            {
                return Fail<AvailabilityResponse>("يجب ربط الفرع بالطبيب قبل إضافة مواعيد فيه");
            }

            if (await repo.HasAvailabilityConflictAsync(doctorProfileId, request.Date, request.StartTime, request.EndTime, excludeId, cancellationToken))
            {
                return Fail<AvailabilityResponse>("موعد الإتاحة يتعارض مع موعد آخر للطبيب");
            }

            return null;
        }

        private static AvailabilityResponse Map(Availability slot)
        {
            return new AvailabilityResponse(
                slot.Id,
                slot.Date,
                slot.StartTime,
                slot.EndTime,
                slot.IsBooked,
                slot.LocationId,
                slot.Location?.Name ?? string.Empty);
        }

        private static ApiResponse<T> Fail<T>(string message, int statusCode = 400)
        {
            return ApiResponse<T>.Failure(message, statusCode: statusCode);
        }
    }
}
