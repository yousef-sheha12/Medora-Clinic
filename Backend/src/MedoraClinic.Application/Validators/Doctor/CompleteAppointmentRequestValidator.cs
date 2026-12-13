using FluentValidation;
using MedoraClinic.Application.DTOs.Doctor;

namespace MedoraClinic.Application.Validators.Doctor;

public sealed class CompleteAppointmentRequestValidator
    : AbstractValidator<CompleteAppointmentRequest>
{
    public CompleteAppointmentRequestValidator()
    {
        RuleFor(request => request.Notes)
            .NotEmpty()
            .WithMessage("ملاحظات الاستشارة مطلوبة لإكمال الموعد.")
            .MaximumLength(4000)
            .WithMessage("ملاحظات الاستشارة يجب ألا تتجاوز 4000 حرف.");
    }
}
