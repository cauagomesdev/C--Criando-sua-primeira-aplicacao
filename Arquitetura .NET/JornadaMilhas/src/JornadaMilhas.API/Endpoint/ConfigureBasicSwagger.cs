// No curso é "using Microsoft.OpenApi.Models;" (Swashbuckle 6 / Microsoft.OpenApi 1).
// Com Swashbuckle 10 (Microsoft.OpenApi 2) os tipos ficam direto em Microsoft.OpenApi.
using Microsoft.OpenApi;

namespace JornadaMilhas.API.Endpoint;

public static class ConfigureBasicSwagger
{
    public static void ConfigureSwaggerBearer(this IServiceCollection services)
    {
        ConfigureAppServiceSwagger(services);
    }

    internal static void ConfigureAppServiceSwagger(IServiceCollection services)
    {
        services.AddSwaggerGen(
                    swagger =>
                    {
                        swagger.SwaggerDoc("v1", new OpenApiInfo { Title = "Jornada Milhas API", Version = "v1" });
                        swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                        {
                            Name = "Authorization",
                            Type = SecuritySchemeType.ApiKey,
                            Scheme = "Bearer",
                            BearerFormat = "JWT",
                            In = ParameterLocation.Header,
                            Description = "Header de autorização de esquema JWT usando Bearer.",
                        });
                        // No Microsoft.OpenApi 2 a referência ao esquema "Bearer" é um OpenApiSecuritySchemeReference
                        // (antes: OpenApiSecurityScheme com Reference = new OpenApiReference { ... }).
                        swagger.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                        {
                            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                        });
                    });
    }
}
