using VeterinaryClinic.Application.Contracts.Appointments;
using VeterinaryClinic.Application.Contracts.Breeds;
using VeterinaryClinic.Application.Contracts.Owners;
using VeterinaryClinic.Application.Contracts.Pets;
using VeterinaryClinic.Application.Contracts.Specializations;
using VeterinaryClinic.Application.Contracts.Veterinarians;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;
using VeterinaryClinic.Application.Services;
using VeterinaryClinic.Api;
using VeterinaryClinic.Infrastructure.PostgreSQL;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Infrastructure.RabbitMq;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
var clientOrigin = builder.Configuration["ClientOrigin"]
    ?? throw new InvalidOperationException("Не задан адрес клиента ClientOrigin");
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(clientOrigin)
    .WithMethods("GET", "POST", "PUT", "DELETE")
    .AllowAnyHeader()));
builder.Services.AddOpenApi();
var connectionString = builder.Configuration.GetConnectionString("clinicdb");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("Не задана строка подключения ConnectionStrings:clinicdb");
builder.Services.AddClinicPostgreSql(connectionString);
builder.Services.AddScoped<IBreedService, BreedService>();
builder.Services.AddScoped<ISpecializationService, SpecializationService>();
builder.Services.AddScoped<IOwnerService, OwnerService>();
builder.Services.AddScoped<IVeterinarianService, VeterinarianService>();
builder.Services.AddScoped<IPetService, PetService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.AddRabbitMQClient("clinic-rabbitmq");
builder.Services.AddHostedService<RabbitMqAppointmentConsumer>();
builder.Services.AddHealthChecks();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
    await db.Database.MigrateAsync();
}
app.UseExceptionHandler();
app.UseCors();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.MapControllers();
app.MapHealthChecks("/health");
app.Run();
