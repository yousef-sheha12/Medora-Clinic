namespace MedoraClinic.Application.DTOs.Doctor
{
    public sealed record DoctorCalendarDayResponse(
    DateTime Date,
    IReadOnlyCollection<DoctorScheduleResponse> Appointments);
}
