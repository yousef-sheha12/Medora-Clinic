using MedoraClinic.Application.Common;
using MedoraClinic.Application.DTOs.Doctor;
using MedoraClinic.Application.Interfaces.IRepos;
using MedoraClinic.Application.Interfaces.IServices;
using MedoraClinic.Domain.Entities;

namespace MedoraClinic.Application.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository repo;
        public DoctorService(IDoctorRepository repo) => this.repo = repo;



        public async Task<ApiResponse<object>> AddLocationAsync(int userId, int locationId, CancellationToken cancellationToken = default)
        {
            var doctor = await repo.GetDoctorByUserIdAsync(userId, cancellationToken);
            if (doctor?.User is null)
                return Fail<object>("الطبيب غير موجود", 404);

            var location = await repo.GetLocationAsync(locationId, cancellationToken);
            if (location is null)
                return Fail<object>("الفرع غير موجود", 404);

            var existing = await repo.GetDoctorLocationAsync(doctor.Id, locationId, cancellationToken);
            if (existing is not null)
                return Fail<object>("الفرع مرتبط بالطبيب بالفعل", 404);

            await repo.AddDoctorLocationAsync(
            new DoctorLocation
            {
                DoctorId = doctor.Id,
                LocationId = locationId
            },
            cancellationToken);

            await repo.SaveChangesAsync(cancellationToken);

            return ApiResponse<object>.Success(message: "تم ربط الفرع بالطبيب");
        }

        public async Task<ApiResponse<ICollection<DoctorLocationResponse>>> GetMyLocationsAsync(int userId, CancellationToken cancellationToken = default)
        {
            var doctor = await repo.GetDoctorByUserIdAsync(userId, cancellationToken);
            if (doctor?.User is null)
                return Fail<ICollection<DoctorLocationResponse>>("الطبيب غير موجود", 404);

            var links = await repo.GetDoctorLocationsAsync(doctor.Id, cancellationToken);
            var locations = links.Where(link => link.Location is not null)
                .Select(link => new DoctorLocationResponse
                {
                    LocationId = link.Location!.Id,
                    Name = link.Location.Name,
                    Address = link.Location.Address,
                    City = link.Location.City,
                    Phone = link.Location.Phone
                }).ToArray();

            return ApiResponse<ICollection<DoctorLocationResponse>>.Success(locations, "تم جلب الفروع");
        }

        public async Task<ApiResponse<DoctorProfileResponse>> GetMyProfileAsync(int userId, CancellationToken cancellationToken = default)
        {
            var doctor = await repo.GetDoctorByUserIdAsync(userId, cancellationToken);
            if (doctor?.User is null)
                return Fail<DoctorProfileResponse>("الطبيب غير موجود", 404);

            return ApiResponse<DoctorProfileResponse>.Success(MapProfile(doctor), "تم جلب الملف الشخصي");
        }

        public async Task<ApiResponse<object>> RemoveLocationAsync(int userId, int locationId, CancellationToken cancellationToken = default)
        {
            var doctor = await repo.GetDoctorByUserIdAsync(userId, cancellationToken);
            if (doctor is null)
                return Fail<object>("الطبيب غير موجود", 404);

            var link = await repo.GetDoctorLocationAsync(doctor.Id, locationId, cancellationToken);
            if (link is null)
                return Fail<object>("الفرع غير مرتبط بالطبيب", 404);

            if (await repo.HasAvailabilityAtLocationAsync(doctor.Id, locationId, cancellationToken))
                return Fail<object>("لا يمكن إزالة الفرع لوجود مواعيد إتاحة مرتبطة به");

            repo.RemoveDoctorLocation(link);
            await repo.SaveChangesAsync(cancellationToken);

            return ApiResponse<object>.Success(message: "تم إلغاء ربط الفرع");
        }

        public async Task<ApiResponse<DoctorProfileResponse>> UpdateMyProfileAsync(int userId, UpdateDoctorProfileRequest request, CancellationToken cancellationToken = default)
        {
            var doctor = await repo.GetDoctorByUserIdAsync(userId, cancellationToken);

            if (doctor?.User is null)
                return Fail<DoctorProfileResponse>("الطبيب غير موجود", 404);

            if (request.Price <= 0)
                return Fail<DoctorProfileResponse>("السعر يجب أن يكون أكبر من صفر.");

            if (string.IsNullOrWhiteSpace(request.Bio))
                return Fail<DoctorProfileResponse>("النبذة التعريفية مطلوبة.");

            if (string.IsNullOrWhiteSpace(request.ContactNumber))
                return Fail<DoctorProfileResponse>("رقم التواصل مطلوب.");

            if (!await repo.SpecialityExistsAsync(request.SpecialityId, cancellationToken))
                return Fail<DoctorProfileResponse>("التخصص غير موجود.", 404);

            doctor.SpecialityId = request.SpecialityId;
            doctor.Bio = request.Bio;
            doctor.Price = request.Price;
            doctor.ContactNumber = request.ContactNumber;

            await repo.SaveChangesAsync(cancellationToken);

            var updatedDoctor = await repo.GetDoctorByUserIdAsync(userId, cancellationToken);

            if (updatedDoctor?.User is null || updatedDoctor.Speciality is null)
                return Fail<DoctorProfileResponse>("تعذر تحميل الملف بعد التحديث.", 500);

            return ApiResponse<DoctorProfileResponse>.Success(MapProfile(updatedDoctor), "تم تحديث الملف الشخصي.");
        }




        private static DoctorProfileResponse MapProfile(DoctorProfile doctor)
        {
            return new DoctorProfileResponse
            {
                DoctorProfileId = doctor.Id,
                UserId = doctor.UserId,
                FullName = doctor.User!.FullName,
                Email = doctor.User.Email,
                ContactNumber = doctor.ContactNumber,
                SpecialityId = doctor.SpecialityId,
                SpecialityName = doctor.Speciality!.Name,
                Price = doctor.Price,
                Bio = doctor.Bio,
                IsApproved = doctor.IsApproved
            };
        }

        private static ApiResponse<T> Fail<T>(string message, int statusCode = 400)
        {
            return ApiResponse<T>.Failure(message, statusCode: statusCode);
        }
    }
}
