using Microsoft.AspNetCore.Mvc;
using Prometheus;
// using Consul;
using RabbitMQ.Client;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Hosting.Server;
using System.Net;
using MongoDB.Driver;
using Microsoft.Extensions.Options;

// Laad je eigen namespaces
using postService.Models; //voor post en media
using postService.Services; // Voor MongoDbService

var builder = WebApplication.CreateBuilder(args);

// Voeg controllers en API-documentatie toe
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Prometheus configuratie (ingeschakeld)
builder.Services.AddSingleton<CollectorRegistry>(Prometheus.Metrics.DefaultRegistry);
builder.Services.AddMetricServer(options => { });

// RabbitMQ configuratie (ingeschakeld)
builder.Services.AddSingleton<IConnection>(sp =>
{
    var factory = new ConnectionFactory
    {
        HostName = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "localhost",
        Port = int.Parse(Environment.GetEnvironmentVariable("RABBITMQ_PORT") ?? "5672")
    };
    return factory.CreateConnectionAsync().GetAwaiter().GetResult();
});

builder.Services.AddSingleton<IChannel>(sp =>
{
    var connection = sp.GetRequiredService<IConnection>();
    return connection.CreateChannelAsync().GetAwaiter().GetResult();
});

// MongoDB configuratie (toegevoegd)
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDb")); // Zorg dat 'MongoDb' in appsettings.json staat

builder.Services.AddSingleton<MongoDbService>();

// // Voeg Consul-client toe (uitgeschakeld)
// builder.Services.AddSingleton<IConsulClient, ConsulClient>(p => new ConsulClient(consulConfig =>
// {
//     consulConfig.Address = new Uri("http://consul:8500");
// }));

var app = builder.Build();

// // Consul registratie (uitgeschakeld)
// var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
// var consulClient = app.Services.GetRequiredService<IConsulClient>();

// lifetime.ApplicationStarted.Register(async () =>
// {
//     var server = app.Services.GetRequiredService<IServer>();
//     var addressFeature = server.Features.Get<IServerAddressesFeature>();
//     var address = addressFeature?.Addresses.FirstOrDefault();

//     if (address != null)
//     {
//         var uri = new Uri(address);
//         var host = Dns.GetHostName();
//         var port = uri.Port;

//         var registration = new AgentServiceRegistration
//         {
//             ID = $"postservice-{Guid.NewGuid()}",
//             Name = "postservice",
//             Address = host,
//             Port = port,
//             Tags = new[] { "post-service", "api" },
//             Check = new AgentServiceCheck
//             {
//                 HTTP = $"http://{host}:{port}/health",
//                 Interval = TimeSpan.FromSeconds(10),
//                 Timeout = TimeSpan.FromSeconds(5)
//             }
//         };

//         await consulClient.Agent.ServiceRegister(registration);
//         Console.WriteLine($"PostService geregistreerd bij Consul op {host}:{port}");
//     }
// });

// lifetime.ApplicationStopping.Register(async () =>
// {
//     var services = await consulClient.Agent.Services();
//     var serviceEntries = services.Response
//         .Where(s => s.Value.Service == "postservice")
//         .Select(s => s.Value.ID)
//         .ToList();

//     foreach (var serviceId in serviceEntries)
//     {
//         await consulClient.Agent.ServiceDeregister(serviceId);
//         Console.WriteLine($"PostService {serviceId} verwijderd uit Consul");
//     }
// });

// Health Check Endpoint
app.MapGet("/health", () => Results.Ok("Healthy"));

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Prometheus endpoint uitgeschakeld
app.UseMetricServer();
app.UseHttpMetrics();

app.Run();