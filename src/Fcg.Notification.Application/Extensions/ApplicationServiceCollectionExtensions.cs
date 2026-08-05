using Fcg.Notification.Application.Behaviors;
using Fcg.Notification.Application.UseCase.ApprovedPaymentEmail;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Fcg.Notification.Application.Extensions
{
    public static class ApplicationServiceCollectionExtensions
    {
        public static IServiceCollection AddAplicationServices(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblies(typeof(SendPaymentApprovedEmailCommand).Assembly);
            });
           
            services.AddScoped(typeof(IPipelineBehavior<,>), typeof(IdempotencyBehavior<,>));
            return services;
        }
    }
}
