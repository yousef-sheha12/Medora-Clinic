namespace MedoraClinic.Application.DTOs.Doctor
{
    public sealed record AvailabilityResponse(
    int Id,
    DateTime Date,
    TimeSpan StartTime,
    TimeSpan EndTime,
    bool IsBooked,
    int LocationId,
    string LocationName);
}
