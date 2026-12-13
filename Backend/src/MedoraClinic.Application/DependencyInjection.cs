using MedoraClinic.Application.Interfaces.IServices;
using MedoraClinic.Application.Services;
using MedoraClinic.Application.Validators.Auth;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MedoraClinic.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services,IConfiguration configuration)
    {

        services.AddValidatorsFromAssemblyContaining<RegisterDoctorDtoValidator>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IDoctorService, DoctorService>();
        services.AddScoped<IAvailabilityService, AvailabilityService>();
        services.AddScoped<IAppointmentService, AppointmentService>();

        return services;
    }
}
