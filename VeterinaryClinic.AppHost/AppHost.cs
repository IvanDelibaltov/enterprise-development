var builder = DistributedApplication.CreateBuilder(args);

const string rabbitMqName = "clinic-rabbitmq";
const string queue = "clinic.appointments";
const string exchange = "clinic";
const string routingKey = "appointments.generated";
const string connectRetryKey = "Aspire__RabbitMQ__Client__MaxConnectRetryCount";

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume();
var database = postgres.AddDatabase("clinicdb");
var rabbitMq = builder.AddRabbitMQ(rabbitMqName)
    .WithManagementPlugin();

var api = builder.AddProject<Projects.VeterinaryClinic_Api>("veterinaryclinic-api")
    .WithReference(database)
    .WaitFor(database)
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq)
    .WithEnvironment("RabbitMQ__QueueName", queue)
    .WithEnvironment("RabbitMQ__ExchangeName", exchange)
    .WithEnvironment("RabbitMQ__RoutingKey", routingKey)
    .WithEnvironment(connectRetryKey, "5")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.VeterinaryClinic_Generator_RabbitMq>(
        "veterinaryclinic-generator", launchProfileName: null)
    .WithHttpEndpoint()
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq)
    .WaitFor(api)
    .WithEnvironment("RabbitMQ__QueueName", queue)
    .WithEnvironment("RabbitMQ__ExchangeName", exchange)
    .WithEnvironment("RabbitMQ__RoutingKey", routingKey)
    .WithEnvironment(connectRetryKey, "5");

builder.AddProject<Projects.VeterinaryClinic_Client>("veterinaryclinic-client")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
