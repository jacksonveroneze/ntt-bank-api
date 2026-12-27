using System.Diagnostics.CodeAnalysis;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using NttBankApi.Application;

namespace NttBankApi.Infrastructure.Extensions;

[ExcludeFromCodeCoverage]
public static class MapperExtensions
{
    public static IServiceCollection AddMapper(
        this IServiceCollection services, params IRegister[] registers)
    {
        var config = TypeAdapterConfig.GlobalSettings;

        config.RequireExplicitMapping = true;
        config.RequireDestinationMemberSource = true;

        config.Scan(typeof(MapperExtensions).Assembly);
        config.Scan(typeof(AssemblyReference).Assembly);

        config.Apply(registers);

        services.AddSingleton(config);

        services.AddSingleton<IMapper, ServiceMapper>();

        return services;
    }
}
