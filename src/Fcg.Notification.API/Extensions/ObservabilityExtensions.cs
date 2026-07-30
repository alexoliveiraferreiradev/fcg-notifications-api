using Fcg.Notification.Infrastructure.Caching;

namespace Fcg.Notification.API.Extensions
{
    public static class ObservabilityExtensions
    {
        public static IServiceCollection AddHealtchCheckExtension(this IServiceCollection services,IConfiguration configuration)
        {
            var redisConfig = configuration.GetSection(RedisSettings.RedisSectionName).Get<RedisSettings>();
            ArgumentNullException.ThrowIfNull(redisConfig, nameof(RedisSettings));

            var connectionString = $"{redisConfig.Host}:{redisConfig.Port},password={redisConfig.Password}";

            services.AddHealthChecks()
               .AddRedis(
                   connectionString,
                   name: "redis-healthcheck",
                   tags: new[] { "ready" });

            return services;
        }

        //private static IServiceCollection AddSerilogExtension(this IServiceCollection services,IConfiguration configuration)
        //{
        //    configuration.Host.UseSerilog((context, configuration) =>
        //    {
        //        configuration.ReadFrom.Configuration(context.Configuration);
        //        configuration.MinimumLevel.Information();
        //        configuration.Filter.ByExcluding(logEvent => logEvent.Exception is HttpRequestException &&
        //        logEvent.Exception.Message.Contains("Nenhuma conexão pôde ser feita"));
        //    });

        //    return services;
        //}
    }
}
