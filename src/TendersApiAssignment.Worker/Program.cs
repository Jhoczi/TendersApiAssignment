using TendersApiAssignment.Infrastructure.Extensions;
using TendersApiAssignment.Infrastructure.External;
using TendersApiAssignment.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddInfrastructureDependenciesToWorker(builder.Configuration);

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
