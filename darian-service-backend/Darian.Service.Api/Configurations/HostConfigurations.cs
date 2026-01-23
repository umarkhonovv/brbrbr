namespace Darian.Service.Api.Configurations;

public static partial class HostConfigurations
{
    public static ValueTask<WebApplicationBuilder> ConfigureAsync(this WebApplicationBuilder builder)
    {
        builder
            //.AddHttpClients()
            .AddCaching()
            .AddBusinessLogicInfrastructure()
            .AddIdentityInfrastructure()
            .AddPersistence()
            .AddExposers()
            .AddDevTools()
            .AddMappers()
            .AddValidators()
            .AddMediator()
            .AddSerializers()
            .AddEventBus()
            .AddCustomCors();
        return new ValueTask<WebApplicationBuilder>(builder);
    }

    public static ValueTask<WebApplication> ConfigureAsync(this WebApplication app)
    {

        app
            .UseCustomCors()
            .UseExposers();
        
        return new(app);
    }
}