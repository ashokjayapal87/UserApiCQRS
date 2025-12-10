using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace UserApiCQRS.application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection ConfigureApplicationService(this IServiceCollection services)
    {
        services.AddMediatR(config => config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddAutoMapper(cfg => cfg.AddMaps(Assembly.GetExecutingAssembly()));
        //services.AddAutoMapper(typeof(AutoMapperConfig));

        return services;
    }
}
