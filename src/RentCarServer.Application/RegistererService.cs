using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RentCarServer.Application.Behaviors;

namespace RentCarServer.Application;

public static class RegistererService
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        _ = services.AddMediatR(cfr =>
        {
            _ = cfr.RegisterServicesFromAssemblies(typeof(RegistererService).Assembly);
            _ = cfr.AddOpenBehavior(typeof(ValidationBehavior<,>));
            _ = cfr.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        _ = services.AddValidatorsFromAssembly(typeof(RegistererService).Assembly);
        return services;
    }
}
