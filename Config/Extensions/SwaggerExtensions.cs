using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using Api.Config.Options;

namespace Api.Config.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerDocsExtension(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AppInfoOptions>(configuration.GetSection(AppInfoOptions.SectionName));

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        services.AddOptions<SwaggerGenOptions>()
            .Configure<IOptions<AppInfoOptions>>((options, appInfoOptions) =>
            {
                var appInfo = appInfoOptions.Value;

                options.SwaggerDoc(appInfo.Api.Version, new OpenApiInfo
                {
                    Title = appInfo.Name,
                    Version = appInfo.Api.Version,
                    Description = appInfo.Description,
                    License = new OpenApiLicense
                    {
                        Name = appInfo.License.Name,
                        Url = new Uri(appInfo.License.Url)
                    },
                    Contact = new OpenApiContact
                    {
                        Name = appInfo.Owner.Name,
                        Email = appInfo.Owner.Email,
                        Url = new Uri(appInfo.Owner.Website)
                    }
                });
            });

        return services;
    }

    public static WebApplication UseSwaggerDocsExtension(this WebApplication app)
    {
        var appInfoOptions = app.Services.GetRequiredService<IOptions<AppInfoOptions>>();
        var appInfo = appInfoOptions.Value;

        var jwtOptions = app.Services.GetRequiredService<IOptions<JwtOptions>>();
        var jwt = jwtOptions.Value;

        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.RoutePrefix = "swagger";
            options.DocumentTitle = $"{jwt.Key} API Docs";
            options.SwaggerEndpoint(
                $"/swagger/{appInfo.Api.Version}/swagger.json",
                $"{appInfo.Name} {appInfo.Api.Version}");
            options.EnablePersistAuthorization();
            options.EnableDeepLinking();
            options.EnableFilter();
            options.DisplayRequestDuration();
            options.DefaultModelExpandDepth(2);
        });

        return app;
    }
}