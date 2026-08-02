using Fcg.Notification.Application.Extensions;
using Fcg.Notification.Infrastructure.Extensions;

namespace Fcg.Notification.API.Extensions
{
    public static class ServiceExtensions
    {
        public static WebApplicationBuilder AddServicesExtensions(this WebApplicationBuilder builder)
        {
            builder.AddObservabilityExtension();
            builder.Services.AddAplicationServices();
            builder.Services.AddInfrastructure(builder.Configuration);
            return builder;
        }
      
    }
}
