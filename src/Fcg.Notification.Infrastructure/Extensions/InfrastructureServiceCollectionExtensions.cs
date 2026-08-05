using Fcg.Core.Abstractions.Interfaces;
using Fcg.Notification.Application.Common.Interfaces;
using Fcg.Notification.Application.Ports;
using Fcg.Notification.Domain.Repositories;
using Fcg.Notification.Infrastructure.Idempotency;
using Fcg.Notification.Infrastructure.Persistence;
using Fcg.Notification.Infrastructure.Repository;
using Fcg.Notification.Infrastructure.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Fcg.Notification.Infrastructure.Extensions
{
    public static class InfrastructureServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMessageBrokerExtension(configuration);
            services.AddCachingExtension(configuration);
            services.AddHealthCheckExtension(configuration);
            services.AddDbContextExtension(configuration);
            services.AddScoped<IUserSnapshotRepository,UserSnapshotRepository>();   
            services.AddScoped<INotificationRepository, NotificationRepository>();           
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IIdempotencyService, RedisIdempotencyService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }


    }
}
