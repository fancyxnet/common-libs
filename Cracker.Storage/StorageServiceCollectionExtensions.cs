using Microsoft.Extensions.DependencyInjection;

namespace Cracker.Storage;

public static class StorageServiceCollectionExtensions
{
    public static IServiceCollection AddStorage(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddSingleton<IObjectStorageFactory, ObjectStorageFactory>();

        return services;
    }
}
