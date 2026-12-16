using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using VeterinaryClinic.Application.Contracts.Appointments;
using VeterinaryClinic.Application.Services;
using VeterinaryClinic.Domain.Data;
using VeterinaryClinic.Generator;
using VeterinaryClinic.Tests.TestDoubles;

namespace VeterinaryClinic.Tests;

/// <summary>
/// Проверяет генерацию, передачу партиями и обработку контрактов прикладным сервисом.
/// </summary>
public class AppointmentGeneratorTests
{
    /// <summary>
    /// Формирует настройки генератора для тестовых сценариев
    /// </summary>
    /// <returns>Настройки генератора</returns>
    private static IOptions<AppointmentGeneratorOptions> CreateOptions() => Options.Create(
        new AppointmentGeneratorOptions
        {
            BatchSize = 4,
            PayloadLimit = 10,
            WaitTimeSeconds = 0,
            RoomNumbers = [101, 201, 301, 401, 501, 601],
            CompatiblePairs =
            [
                new() { PetId = 1, VeterinarianId = 1 },
                new() { PetId = 3, VeterinarianId = 2 },
                new() { PetId = 5, VeterinarianId = 3 },
                new() { PetId = 7, VeterinarianId = 4 },
                new() { PetId = 9, VeterinarianId = 5 },
                new() { PetId = 21, VeterinarianId = 10 }
            ]
        });

    /// <summary>
    /// Проверяет совместимость питомцев и ветеринаров, допустимость даты и отсутствие повторяющихся слотов
    /// </summary>
    [Fact]
    public void GeneratedAppointmentsAreCompatibleAndHaveDistinctSlots()
    {
        var options = CreateOptions();
        var generator = new AppointmentGenerator(options);
        var requests = generator.Generate(4).Concat(generator.Generate(6)).ToArray();
        Assert.Equal(10, requests.Length);
        Assert.Equal(requests.Length, requests.Select(x => (x.AppointmentDate, x.RoomNumber)).Distinct().Count());

        Assert.All(requests, request =>
        {
            var pet = VeterinaryClinicTestData.Pets.Single(x => x.Id == request.PetId);
            var veterinarian = VeterinaryClinicTestData.Veterinarians.Single(x => x.Id == request.VeterinarianId);
            Assert.Equal(pet.Breed.AnimalType, veterinarian.Specialization.AnimalType);
            Assert.InRange(request.AppointmentDate, DateTime.Today, DateTime.Today.AddYears(5));
            Assert.Equal(DateTimeKind.Unspecified, request.AppointmentDate.Kind);
            Assert.Contains(request.RoomNumber, options.Value.RoomNumbers);
        });
    }

    /// <summary>
    /// Проверяет сохранение сгенерированных контрактов через прикладной сервис
    /// </summary>
    [Fact]
    public async Task GeneratedAppointmentsCanBeSavedThroughApplicationService()
    {
        var services = new ServiceCollection();
        services.AddTestRepositories();
        services.AddScoped<IAppointmentService, AppointmentService>();
        await using var provider = services.BuildServiceProvider();
        await ClinicTestSeed.SeedClinicTestDataAsync(provider);
        await using var scope = provider.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IAppointmentService>();
        var cancellationToken = TestContext.Current.CancellationToken;
        var before = (await service.AppointmentsAsync(cancellationToken)).Count;

        var generator = new AppointmentGenerator(CreateOptions());
        foreach (var request in generator.Generate(10))
            await service.CreateAsync(request, cancellationToken);

        Assert.Equal(before + 10, (await service.AppointmentsAsync(cancellationToken)).Count);
    }

    /// <summary>
    /// Проверяет соблюдение общего лимита генерации и размеров партий
    /// </summary>
    [Fact]
    public async Task BackgroundServicePublishesExactLimitInBatches()
    {
        var options = CreateOptions();
        var publisher = new RecordingPublisher();
        using var service = new AppointmentGeneratorService(options, new AppointmentGenerator(options),
            publisher, NullLogger<AppointmentGeneratorService>.Instance);
        var cancellationToken = TestContext.Current.CancellationToken;
        await service.StartAsync(cancellationToken);
        await service.ExecuteTask!.WaitAsync(cancellationToken);
        await service.StopAsync(cancellationToken);

        Assert.Equal(new[] { 4, 4, 2 }, publisher.BatchSizes);
    }

    /// <summary>
    /// Тестовый отправитель, сохраняющий размеры опубликованных партий
    /// </summary>
    private sealed class RecordingPublisher : IAppointmentPublisher
    {
        /// <summary>
        /// Размеры отправленных партий контрактов
        /// </summary>
        public List<int> BatchSizes { get; } = [];

        /// <inheritdoc />
        public Task PublishAsync(IReadOnlyList<SaveAppointmentRequest> appointments,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            BatchSizes.Add(appointments.Count);
            return Task.CompletedTask;
        }
    }
}
