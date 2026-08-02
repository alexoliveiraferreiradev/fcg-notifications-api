using Serilog;

namespace Fcg.Notification.API.Extensions
{
    public static class ObservabilityExtensions
    {   
        public static WebApplicationBuilder AddObservabilityExtension(this WebApplicationBuilder builder)
        {
            builder.AddSerilogExtension();
            return builder;
        }
        private static WebApplicationBuilder AddSerilogExtension(this WebApplicationBuilder builder)
        {
            builder.Host.UseSerilog((context, configuration) =>
            {
                configuration.ReadFrom.Configuration(context.Configuration);
                configuration.MinimumLevel.Information();
                configuration.Filter.ByExcluding(logEvent => logEvent.Exception is HttpRequestException &&
                logEvent.Exception.Message.Contains("Nenhuma conexão pôde ser feita"));
            });

            return builder;
        }
    }
}
