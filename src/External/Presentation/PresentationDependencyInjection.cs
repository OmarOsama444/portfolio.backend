using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;

namespace Presentation;

public static class PresentationDependencyInjection
{
    public const string LoginRateLimitPolicy = "login";

    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddControllers()
            .AddApplicationPart(AssemblyRefrence.Assembly)
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        return services;
    }
}
