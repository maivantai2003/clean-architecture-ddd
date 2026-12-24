using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using UserDevice.Application.Abstractions.Persistence;
using UserDevice.Application.Abstractions.Security;
using UserDevice.Infrastructure.Persistence;
using UserDevice.Infrastructure.Persistence.Repositories;
using UserDevice.Infrastructure.Persistence.Security;

namespace UserDevice.Infrastructure.Config
{
    public static class InfrastructureExtensions
    {
        public static IServiceCollection AddInfrastructureConfig(this IServiceCollection services, IConfiguration configuration)
        {
            //services.AddDbContext<UserDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IUserDeviceRepository, UserDeviceRepository>();
            services.AddScoped<IDeviceOtpRepository, DeviceOtpRepository>();
            services.AddSingleton<TimeProvider>(TimeProvider.System);
            services.AddSingleton<IOtpGenerator, OtpGenerator>();
            services.AddSingleton<IOtpHasher, OtpHasher>();
            services.TryAddScoped<IDeviceOtpNotifier, UnconfiguredDeviceOtpNotifier>();
            services.Configure<OtpHashOptions>(
                configuration.GetSection(OtpHashOptions.SectionName));
            return services;
        }
    }
}
