using Application.Common.Interfaces.Storage;
using Infrastructure.Persistence;
using Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class ConfigureInfrastructureServices
{
    public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPersistenceServices(configuration);
        services.AddSingleton<IFileStorage>(_ => new LocalFileStorage(Path.Combine("images", "cards")));
    }
}