using FluentValidation;
using MedoraClinic.Application.DTOs.Doctor;

namespace MedoraClinic.Application.Validators.Doctor;

public sealed class UpdateDoctorProfileRequestValidator
    : AbstractValidator<UpdateDoctorProfileRequest>
{
    public UpdateDoctorProfileRequestValidator()
    {
        RuleFor(request => request.SpecialityId)
            .GreaterThan(0)
            .WithMessage("يجب اختيار تخصص صحيح.");

        RuleFor(request => request.Price)
            .GreaterThan(0)
            .LessThanOrEqualTo(99_999_999.99m)
            .WithMessage("السعر يجب أن يكون أكبر من صفر وبحد أقصى 99,999,999.99.");

        RuleFor(request => request.Bio)
            .NotEmpty()
            .WithMessage("النبذة التعريفية مطلوبة.")
            .MaximumLength(4000)
            .WithMessage("النبذة التعريفية يجب ألا تتجاوز 4000 حرف.");

        RuleFor(request => request.ContactNumber)
            .NotEmpty()
            .WithMessage("رقم التواصل مطلوب.")
            .MaximumLength(20)
            .Matches(@"^\+?[0-9 ()-]{7,20}$")
            .WithMessage("رقم التواصل غير صالح.");
    }
}
