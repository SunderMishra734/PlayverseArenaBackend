using FluentValidation;
using PlayverseArena.API.Validator;
using PlayverseArena.Application.Interfaces.Services;
using PlayverseArena.Application.Interfaces.UnitOfWork;
using PlayverseArena.Application.Services;
using PlayverseArena.Infrastructure.UnitOfWork;

namespace PlayverseArena.API.Core_DI
{
    public static class CommonDependencyResolver
    {
        public static IServiceCollection AddBALDependencies(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IJWTHandlerService, JWTHandlerService>();
            services.AddScoped<IUserService, UserService>();
            services.AddValidatorsFromAssemblyContaining<AuthValidator>();
            return services;
        }

        public static IServiceCollection AddDALDependencies(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }
    }
}
