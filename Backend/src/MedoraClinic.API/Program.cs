using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using MedoraClinic.API.Exceptions;
using MedoraClinic.API.Extensions;
using MedoraClinic.API.Filters;
using MedoraClinic.Application;
using MedoraClinic.Application.Common;
using MedoraClinic.Infrastructure;
using MedoraClinic.Infrastructure.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi.Models;

DotEnvLoader.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
    options.Filters.Add<FluentValidationFilter>())
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));


builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .SelectMany(entry => entry.Value?.Errors.Select(error => error.ErrorMessage)
                ?? Enumerable.Empty<string>())
            .ToArray();

        var failure = ApiResponse<object>.Failure(
            "البيانات المرسلة غير صحيحة.",
            errors,
            StatusCodes.Status400BadRequest);
        failure.TraceId = context.HttpContext.TraceIdentifier;

        return new BadRequestObjectResult(failure);
    };
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("auth", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.ContentType = "application/json; charset=utf-8";

        var failure = ApiResponse<object>.Failure(
            "عدد كبير من المحاولات. انتظر قليلاً ثم حاول مرة أخرى.",
            statusCode: StatusCodes.Status429TooManyRequests);
        failure.TraceId = context.HttpContext.TraceIdentifier;

        await context.HttpContext.Response.WriteAsJsonAsync(failure, cancellationToken);
    };
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });
});

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication(builder.Configuration);
builder.Services.AddApiAuthentication(builder.Configuration);
builder.Services.AddOpenApi();



builder.Services.AddCors(options => options.AddPolicy("Frontend",
    policy =>
    {
        policy.AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod();
    }
));

var app = builder.Build();

app.UseExceptionHandler();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("Frontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.Run();
