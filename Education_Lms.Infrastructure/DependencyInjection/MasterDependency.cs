using Education_Lms.Application.Interfaces.Repositories.Auth;
using Education_Lms.Application.Interfaces.Repositories.Master;
using Education_Lms.Application.Interfaces.Services.Auth;
using Education_Lms.Infrastructure.Repositories.Auth;
using Education_Lms.Infrastructure.Repositories.Master;
using Education_Lms.Infrastructure.Security;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Education_Lms.Infrastructure;

public static class MasterDependency
{
    public static IServiceCollection AddMasterRepositories(this IServiceCollection services)
    {
        services.AddScoped<ICountryMasterRepository, CountryMasterRepository>();
        services.AddScoped<IUserMasterRepository, UserMasterRepository>();


        // Authentication Repository
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        return services;
    }
}
