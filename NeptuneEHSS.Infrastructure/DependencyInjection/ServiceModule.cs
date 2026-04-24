using Microsoft.Extensions.DependencyInjection;
using NeptuneEHSS.Application.Interfaces;
using NeptuneEHSS.Application.Services;
using NeptuneEHSS.Domain.Interfaces;
using NeptuneEHSS.Infrastructure.Repositories;
using NeptuneEHSS.Infrastructure.Services;

namespace NeptuneEHSS.Infrastructure.DependencyInjection;

public class ServiceModule
{
    public static void Register(IServiceCollection services)
    {
        // Infrastructure specific
        services.AddScoped<IIncidentRepository, IncidentRepository>();
        services.AddScoped<IAuthService, AuthService>();

        // Application specific 
        services.AddScoped<IIncidentService, IncidentService>();
    }
}