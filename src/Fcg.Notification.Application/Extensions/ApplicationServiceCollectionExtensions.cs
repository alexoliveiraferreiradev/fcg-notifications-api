using Fcg.Notification.Application.Common.Interfaces;
using Fcg.Notification.Application.UseCase.ApprovedPaymentEmail;
using Fcg.Notification.Application.UseCase.DeliveryFailedEmail;
using Fcg.Notification.Application.UseCase.RejectPaymentEmail;
using Fcg.Notification.Application.UseCase.WelcomeEmail;
using Microsoft.Extensions.DependencyInjection;

namespace Fcg.Notification.Application.Extensions
{
    internal static class ApplicationServiceCollectionExtensions
    {
        public static IServiceCollection AddAplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ISendPaymentApprovedEmailUseCase, SendPaymentApprovedEmailUseCase>();
            services.AddScoped<ISendWelcomeEmailUseCase, SendWelcomeEmailUseCase>();
            services.AddScoped<ISendPaymentRejectUseCase, SendPaymentRejectUseCase>();
            services.AddScoped<ISendDeliveryFailedEmailUseCase, SendDeliveryFailedEmailUseCase>();
            return services;
        }
    }
}
