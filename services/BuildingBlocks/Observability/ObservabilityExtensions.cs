using Microsoft.AspNetCore.Builder;
using Serilog;
using Serilog.Formatting.Compact;
using Serilog.Sinks.Network;
namespace Observability
{
    public static class ObservabilityExtensions
    {
        public static WebApplicationBuilder AddObservability(this WebApplicationBuilder builder)
        {
            var serviceName =
                Environment.GetEnvironmentVariable("SERVICE_NAME")
                ?? builder.Configuration["ServiceInfo:Name"]
                ?? "UnknownService";

            var environment =
                builder.Environment.EnvironmentName;

            var logstashEndpoint =
                builder.Configuration["Logging:LogstashEndpoint"]
                ?? "tcp://logstash:5000";

            Log.Logger = new LoggerConfiguration()
                .Enrich.FromLogContext()

                .Enrich.WithProperty(
                    "Service",
                    serviceName)

                .Enrich.WithProperty(
                    "Environment",
                    environment)

                .WriteTo.Console(new CompactJsonFormatter())
                .WriteTo.TCPSink(logstashEndpoint).CreateLogger();

            builder.Host.UseSerilog();
            builder.Services.AddOpenTelemetryObservability(builder.Configuration,serviceName);
            return builder;
        }
    }
}
