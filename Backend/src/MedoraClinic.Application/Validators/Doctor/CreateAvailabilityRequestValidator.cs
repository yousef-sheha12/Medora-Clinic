using FluentValidation;
using MedoraClinic.Application.DTOs.Doctor;

namespace MedoraClinic.Application.Validators.Doctor;

public sealed class CreateAvailabilityRequestValidator
    : AbstractValidator<CreateAvailabilityRequest>
{
    public CreateAvailabilityRequestValidator()
    {
        RuleFor(request => request.Date)
            .Must(date => date.Date >= DateTime.UtcNow.Date)
            .WithMessage("لا يمكن إضافة موعد في تاريخ سابق.");

        RuleFor(request => request.StartTime)
            .Must((request, startTime) => startTime < request.EndTime)
            .WithMessage("وقت البداية يجب أن يكون قبل وقت النهاية.");

        RuleFor(request => request.LocationId)
            .GreaterThan(0)
            .WithMessage("يجب اختيار فرع صحيح.");
    }
}
