using Darian.Service.Api.Handlers;
using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Assets;
using Darian.Service.Application.Common.Cars.Service;
using Darian.Service.Application.Common.CashAccounts.Services;
using Darian.Service.Application.Common.CashExpenses.Services;
using Darian.Service.Application.Common.CashTransactions.Services;
using Darian.Service.Application.Common.Clients.Services;
using Darian.Service.Application.Common.Commons.Branches.Services;
using Darian.Service.Application.Common.Expenses.Service;
using Darian.Service.Application.Common.Identity.Service;
using Darian.Service.Application.Common.InventoryTransferStatuses.Services;
using Darian.Service.Application.Common.Invoices.Services;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Application.Common.Notifications;
using Darian.Service.Application.Common.PurchaseDocuments;
using Darian.Service.Application.Common.Regions.Service;
using Darian.Service.Application.Common.Requests.Services;
using Darian.Service.Application.Common.Services.Service;
using Darian.Service.Application.Common.Statistics;
using Darian.Service.Application.Common.Users;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Application.Common.WriteOffs.Services;
using Darian.Service.Application.EventBus.Brokers;
using Darian.Service.Application.Helpers;
using Darian.Service.Application.Models.Notifications;
using Darian.Service.Application.Serializers;
using Darian.Service.Domain.Enums;
using Darian.Service.Domain.Identity;
using Darian.Service.Domain.Notifications;
using Darian.Service.Domain.Settings;
using Darian.Service.Infrastructure.BackgroundServices;
using Darian.Service.Infrastructure.Caching;
using Darian.Service.Infrastructure.Common.Assets.Services;
using Darian.Service.Infrastructure.Common.Cars.Service;
using Darian.Service.Infrastructure.Common.CashAccounts.Services;
using Darian.Service.Infrastructure.Common.CashAccountTransactions.Services;
using Darian.Service.Infrastructure.Common.CashExpenses.Services;
using Darian.Service.Infrastructure.Common.Clients.Services;
using Darian.Service.Infrastructure.Common.Commons.Branches.Service;
using Darian.Service.Infrastructure.Common.Commons.Regions.Service;
using Darian.Service.Infrastructure.Common.Expenses.Service;
using Darian.Service.Infrastructure.Common.Identity.Services;
using Darian.Service.Infrastructure.Common.InventoryTransferStatuses.Services;
using Darian.Service.Infrastructure.Common.Invoices.Service;
using Darian.Service.Infrastructure.Common.Items.Services;
using Darian.Service.Infrastructure.Common.Notifications;
using Darian.Service.Infrastructure.Common.PurchaseDocuments;
using Darian.Service.Infrastructure.Common.Requests.Services;
using Darian.Service.Infrastructure.Common.Services.Services;
using Darian.Service.Infrastructure.Common.Stats;
using Darian.Service.Infrastructure.Common.Users.Services;
using Darian.Service.Infrastructure.Common.Warehouses.Services;
using Darian.Service.Infrastructure.Common.Workers.Service;
using Darian.Service.Infrastructure.Common.WriteOffs.Services;
using Darian.Service.Infrastructure.EventBus.Brokers;
using Darian.Service.Infrastructure.Helpers;
using Darian.Service.Infrastructure.Serializers;
using Darian.Service.Persistence.Caching.Brokers;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Interceptors;
using Darian.Service.Persistence.Repositories;
using Darian.Service.Persistence.Repositories.Identity;
using Darian.Service.Persistence.Repositories.Interface;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using QuestPDF.Infrastructure;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Threading.Channels;
using Telegram.Bot;
using ExceptionHandlerMiddleware = Darian.Service.Api.Middlewares.ExceptionHandlerMiddleware;

namespace Darian.Service.Api.Configurations;

public static partial class HostConfigurations
{
    private static readonly ICollection<Assembly> Assemblies;

    static HostConfigurations()
    {
        Assemblies = Assembly.GetExecutingAssembly().GetReferencedAssemblies().Select(Assembly.Load).ToList();
        Assemblies.Add(Assembly.GetExecutingAssembly());
    }

    private static WebApplicationBuilder AddBusinessLogicInfrastructure(this WebApplicationBuilder builder)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        //HostedService
        //builder.Services.AddHostedService<ItemModelBackgroundService>();
        builder.Services.AddBackgroundServices(builder.Configuration);

        builder.Services.AddHttpContextAccessor(); // Register IHttpContextAccessor        

        builder.Services.AddScoped<IPushNotificationService, PushNotificationService>();
        builder.Services.AddScoped<IUserDeviceService, UserDeviceService>();
        builder.Services.AddScoped<INotificationService, NotificationService>();

        builder.Services.AddScoped<IClientsService, ClientsService>();
        builder.Services.AddScoped<IClientGroupsService, ClientGroupsService>();
        builder.Services.AddScoped<IBranchesService, BranchesService>();
        builder.Services.AddScoped<IRegionsService, RegionsService>();
        builder.Services.AddScoped<IServicesService, ServicesService>();
        builder.Services.AddScoped<IServiceTypesService, ServiceTypesService>();
        builder.Services.AddScoped<IServiceGroupsService, ServiceGroupsService>();
        builder.Services.AddScoped<IWorkersService, WorkersService>();
        builder.Services.AddScoped<IWorkerGroupsService, WorkerGroupsService>();
        builder.Services.AddScoped<IRequestTypesService, RequestTypesService>();
        builder.Services.AddScoped<IRequestStatusesService, RequestStatusesService>();
        builder.Services.AddScoped<IRequestsService, RequestsService>();

        builder.Services.AddScoped<IUserRolesService, UserRolesService>();
        builder.Services.AddScoped<IUserStatusService, UserStatusService>();
        builder.Services.AddScoped<IAssetService, AssetService>();

        builder.Services.AddScoped<ICarsService, CarsService>();
        builder.Services.AddScoped<IExpenseService, ExpenseService>();

        builder.Services.AddScoped<IInventoryTransferStatusService, InventoryTransferStatusService>();

        //Item Services

        builder.Services.AddScoped<IItemsService, ItemsService>();
        builder.Services.AddScoped<IItemBrandsService, ItemBrandService>();
        builder.Services.AddScoped<IItemWarehousesService, ItemWarehousesService>();

        //Warehouse Services
        builder.Services.AddScoped<IWarehousesService, WarehousesService>();
        builder.Services.AddScoped<IBinLocationsService, BinLocationsService>();
        builder.Services.AddScoped<IBinLocationCellsService, BinLocationCellsService>();

        //WriteOffs
        builder.Services.AddScoped<IWriteOffsService, WriteOffsService>();
        builder.Services.AddScoped<IWriteOffReasonsService, WriteOffReasonsService>();
        builder.Services.AddScoped<IWriteOffStatusesService, WriteOffStatusesService>();


        //Purchase Documents
        builder.Services.AddScoped<IPurchaseInvoicesService, PurchaseInvoicesService>();
        builder.Services.AddScoped<IPurchaseOrdersService, PurchaseOrdersService>();
        builder.Services.AddScoped<IPurchaseDeliveryNotesService, PurchaseDeliveryNotesService>();

        //Excel Import
        builder.Services.AddScoped<IExcelFileService, ExcelFileService>();

        //Statistics
        builder.Services.AddScoped<IStatisticsService, StatisticsService>();

        builder.Services.AddScoped<IInvoicesService, InvoicesService>();

        //Cash accounts
        builder.Services.AddScoped<ICashAccountService, CashAccountService>();
        builder.Services.AddScoped<ICashExpenseService, CashExpenseService>();
        builder.Services.AddScoped<ICashTransactionService, CashAccountTransactionService>();

        // invoice
        builder.Services.AddScoped<IInvoiceStatusService, InvoiceStatusService>();

        builder.Services.Configure<InventoryBotSettings>(builder.Configuration.GetSection("InventoryBotSettings"));
        
        return builder;
    }


    private static WebApplicationBuilder AddValidators(this WebApplicationBuilder builder)
    {
        builder.Services.AddValidatorsFromAssemblies(Assemblies).AddFluentValidationAutoValidation();
        return builder;
    }

    private static WebApplicationBuilder AddMappers(this WebApplicationBuilder builder)
    {
        builder.Services.AddAutoMapper(Assemblies);
        return builder;
    }

    private static WebApplicationBuilder AddPersistence(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<AuditableInterceptor>();
        builder.Services.AddScoped<SoftDeletedInterceptor>();

        builder.Services.AddDbContext<ApplicationDbContext>((provider, options) =>
        {
            var auditableInterceptor = provider.GetRequiredService<AuditableInterceptor>();
            var softDeletedInterceptor = provider.GetRequiredService<SoftDeletedInterceptor>();

            options
                .UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
                .EnableDetailedErrors() // Includes more detailed errors (like stack traces)
                .EnableSensitiveDataLogging() // Shows parameter values in logs (be careful in production)
                .AddInterceptors(auditableInterceptor)
                .AddInterceptors(softDeletedInterceptor);
        });


        builder.Services.AddScoped(typeof(IEntityRepositoryBase<,>), typeof(EntityRepositoryBase<,>));
        builder.Services.AddScoped(typeof(IRepositoryBase), typeof(RepositoryBase));

        return builder;
    }

    private static WebApplicationBuilder AddIdentityInfrastructure(this WebApplicationBuilder builder)
    {
        //configuration settings
        builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(nameof(JwtSettings)));

        //register repository
        builder.Services
            .AddScoped<IAccessTokenRepository, AccessTokenRepository>()
            .AddScoped<IRefreshTokenRepository, RefreshTokenRepository>()
            .AddScoped<IUserService, UserService>()
            .AddScoped<IAuthService, AuthService>()
            .AddScoped<IUserContext, UserContext>();


        //register services
        builder.Services
            .AddScoped<IIdentitySecurityTokenGeneratorService, IdentitySecurityTokenGeneratorService>()
            .AddScoped<IIdentitySecurityTokenService, IdentitySecurityTokenService>();

        // register authentication handlers
        var jwtSettings = builder.Configuration.GetSection(nameof(JwtSettings)).Get<JwtSettings>() ??
                          throw new InvalidOperationException("JwtSettings is not configured.");

        // add authentication
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
                {
                    options.RequireHttpsMetadata = false;

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = jwtSettings.ValidateIssuer,
                        ValidIssuer = jwtSettings.ValidIssuer,
                        ValidAudience = jwtSettings.ValidAudience,
                        ValidateAudience = jwtSettings.ValidateAudience,
                        ValidateLifetime = jwtSettings.ValidateLifetime,
                        ValidateIssuerSigningKey = jwtSettings.ValidateIssuerSigningKey,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
                    };
                }
            );

        return builder;
    }

    private static WebApplicationBuilder AddCaching(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<CacheSettings>(builder.Configuration.GetSection(nameof(CacheSettings)));
        builder.Services.AddMemoryCache();
        builder.Services.AddSingleton<ICacheBroker, MemoryCacheBroker>();

        return builder;
    }

    private static WebApplicationBuilder AddHttpClients(this WebApplicationBuilder builder)
    {
        builder.Services.AddTransient<ServiceLayerCookieHandler>();
        builder.Services.AddTransient<HanaCookieHandler>();

        builder.Services.AddHttpClient("sessionKey", void (serviceProvider, client) =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<RequestUris>>().Value;
            client.BaseAddress = new Uri(settings.BaseUri);
        }).AddHttpMessageHandler<ServiceLayerCookieHandler>();

        builder.Services.AddHttpClient("hana", void (serviceProvider, client) =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<HanaSqlUrls>>().Value;
            client.BaseAddress = new Uri(settings.BaseUri);
        }).AddHttpMessageHandler<HanaCookieHandler>();

        return builder;
    }


    private static WebApplicationBuilder AddCustomCors(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowLocalhost3000",
                policy =>
                {
                    policy.WithOrigins(
                            "http://localhost:3000",
                            "http://localhost:3001",
                            "http://localhost:3002",
                            "http://localhost:3003",
                            "https://darian-service.netlify.app",
                            "https://darian-web-services-test.bis-apps.com",
                            "https://darian-services.bis-apps.com",
                            "https://darian-service-web-test.vercel.app")
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
                });
        });

        return builder;
    }

    private static WebApplicationBuilder AddExposers(this WebApplicationBuilder builder)
    {
        builder.Configuration["BotConfiguration:BotToken"] ??= "dummy_token_for_startup";

        builder.Services.AddRouting(options => options.LowercaseUrls = true);
        builder.Services.Configure<RequestUris>(builder.Configuration.GetSection(nameof(RequestUris)));
        builder.Services.Configure<SapUser>(builder.Configuration.GetSection(nameof(SapUser)));
        builder.Services.Configure<HanaUser>(builder.Configuration.GetSection(nameof(HanaUser)));
        builder.Services.Configure<SqlUris>(builder.Configuration.GetSection(nameof(SqlUris)));
        builder.Services.Configure<HanaSqlUrls>(builder.Configuration.GetSection(nameof(HanaSqlUrls)));
        builder.Services.Configure<Notification>(builder.Configuration.GetSection(nameof(Notification)));
        builder.Services.Configure<BotSettings>(builder.Configuration.GetSection(nameof(BotSettings)));
        builder.Services.Configure<BotConfigurations>(builder.Configuration.GetSection(nameof(BotSettings)));
        builder.Services.Configure<SystemSettings>(builder.Configuration.GetSection(nameof(SystemSettings)));

        builder.Services.AddRouting(options => options.LowercaseUrls = true);

        builder.Services.AddHttpClient("tgwebhook")
            .AddTypedClient<ITelegramBotClient>(client
                => new TelegramBotClient(
                    builder.Configuration.GetSection("BotConfiguration").Get<BotConfigurations>()!.BotToken, client));

        builder.Services
            .AddControllers(options =>
                options.Conventions.Add(new RouteTokenTransformerConvention(new RouteTransformer())))
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            });
        builder.Services.AddSingleton<ITelegramBotClient>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<InventoryBotSettings>>().Value;
            if (string.IsNullOrEmpty(settings.BotToken))
                throw new Exception("InventoryBotSettings:BotToken topilmadi!");

            return new TelegramBotClient(settings.BotToken);
        });

        return builder;
    }

    private static WebApplicationBuilder AddSerializers(this WebApplicationBuilder builder)
    {
        // register json serialization settings
        builder.Services.AddSingleton<IJsonSerializationSettingsProvider, JsonSerializationSettingsProvider>();

        return builder;
    }

    private static WebApplicationBuilder AddEventBus(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<IEventBusBroker, EventBusBroker>();
        return builder;
    }

    private static WebApplicationBuilder AddMediator(this WebApplicationBuilder builder)
    {
        builder.Services.AddMediatR(conf => { conf.RegisterServicesFromAssemblies(Assemblies.ToArray()); });

        return builder;
    }

    private static WebApplicationBuilder AddDevTools(this WebApplicationBuilder builder)
    {
        builder.Services.AddEndpointsApiExplorer();
        builder.AddResponseCompressions();

        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "DarianService.ServerApp.Api", Version = "v1" });
            var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description =
                    "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] { }
                }
            });

            c.UseInlineDefinitionsForEnums(); // Optional: shows enum names instead of $ref
            c.SchemaFilter<EnumSchemaFilter>(); // 👈 We’ll define this below

            c.MapType<EDocStatus>(() => new OpenApiSchema()
            {
                Type = "string",
                Enum = Enum.GetNames(typeof(EDocStatus))
                    .Select(name => new OpenApiString(name) as IOpenApiAny)
                    .ToList()
            });

            c.MapType<EPriorty>(() => new OpenApiSchema()
            {
                Type = "string",
                Enum = Enum.GetNames(typeof(EPriorty))
                    .Select(name => new OpenApiString(name) as IOpenApiAny)
                    .ToList()
            });

            c.MapType<ETaskType>(() => new OpenApiSchema()
            {
                Type = "string",
                Enum = Enum.GetNames(typeof(ETaskType))
                    .Select(name => new OpenApiString(name) as IOpenApiAny)
                    .ToList()
            });
        });
        return builder;
    }

    private static WebApplication UseCustomCors(this WebApplication app)
    {
        app.UseCors("AllowLocalhost3000");
        return app;
    }

    private static WebApplication UseExposers(this WebApplication app)
    {
        app.MapControllers();

        if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        using var scope = app.Services.CreateScope();

        HttpContextHelper.Accessor = scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>();
        EnvironmentHelper.WebRootPath = Path.GetFullPath("wwwroot");

        app.UseResponseCompression();
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseCors();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseMiddleware<ExceptionHandlerMiddleware>();
        return app;
    }

    private static WebApplicationBuilder AddResponseCompressions(this WebApplicationBuilder builder)
    {
        builder.Services.AddResponseCompression(option =>
        {
            option.EnableForHttps = true;
            option.Providers.Add<GzipCompressionProvider>();
        });

        builder.Services.Configure<GzipCompressionProviderOptions>(option =>
        {
            option.Level = CompressionLevel.Fastest;
        });

        return builder;
    }

    private static IServiceCollection AddBackgroundServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(Channel.CreateUnbounded<EmployeeNotification>());
        services.AddSingleton(Channel.CreateUnbounded<DevicesNotification>());
        services.AddHostedService<NotificationBackgroundService>();
        services.AddHostedService<TaskRemainingBackgroundService>();

        return services;
    }
}