using Education_Lms.Application.Interfaces.Services;
using Education_Lms.Application.Interfaces.Services.Auth;
using Education_Lms.Application.Interfaces.Services.Master;
using Education_Lms.Application.Services.Auth;
using Education_Lms.Application.Services.Master;
using Microsoft.Extensions.DependencyInjection;

namespace Education_Lms.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Services
        services.AddScoped<ICountryMasterService, CountryMasterService>();
        services.AddScoped<IUserMasterService, UserMasterService>();

        // Authentication Services
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}