namespace MedoraClinic.Application.DTOs.Doctor
{
    public sealed record CreateAvailabilityRequest(
    DateTime Date,
    TimeSpan StartTime,
    TimeSpan EndTime,
    int LocationId);
}
