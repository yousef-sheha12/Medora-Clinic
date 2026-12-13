using MedoraClinic.Domain.Enums;

namespace MedoraClinic.Application.DTOs.Doctor
{
    public sealed record DoctorScheduleResponse(
    int AppointmentId,
    AppointmentStatus Status,
    string Notes,
    DateTime Date,
    TimeSpan StartTime,
    TimeSpan EndTime,
    int AvailabilityId,
    string PatientName,
    string PatientEmail,
    string PatientContactNumber,
    int LocationId,
    string LocationName);
}
