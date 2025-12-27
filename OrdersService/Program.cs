using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using OrdersService.Data;
using OrdersService.RabbitMq;
using OrdersService.Services;

var webAppBuilder = WebApplication.CreateBuilder(args);

webAppBuilder.Services.AddControllers();
webAppBuilder.Services.AddEndpointsApiExplorer();
webAppBuilder.Services.AddSwaggerGen(swaggerOptions =>
{
    swaggerOptions.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo()
    {
        Title = "Online Store Orders Service API",
        Version = "v1",
        Description = "API for Orders Microservice"
    });
});

webAppBuilder.Services.AddDbContext<OrderDataContext>(dbOptions =>
{
    dbOptions.UseNpgsql(webAppBuilder.Configuration.GetConnectionString("DefaultConnection"),
        postgresOptions => postgresOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorCodesToAdd: null));
});

webAppBuilder.Services.AddScoped<IOrdersService, OrderService>();
webAppBuilder.Services.AddHttpClient<IPaymentServiceClient, PaymentServiceClient>();
webAppBuilder.Services.AddHostedService<OutboxProcessor>();
webAppBuilder.Services.AddHostedService<RabbitMqListener>();
webAppBuilder.Services.AddScoped<IRabbitMqService, RabbitMqService>();

webAppBuilder.Services.AddCors(corsOptions =>
{
    corsOptions.AddPolicy("PermitAll", policyBuilder =>
    {
        policyBuilder.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var application = webAppBuilder.Build();

if (application.Environment.IsDevelopment())
{
    application.UseSwagger();
    application.UseSwaggerUI();
    UpdateDatabaseSchema(application);
}

application.UseCors("PermitAll");
application.UseRouting();
application.MapControllers();

application.MapGet("/health", () => Results.Ok(new { State = "Operational", Time = DateTime.UtcNow }));

application.Run("http://0.0.0.0:8080");

static void UpdateDatabaseSchema(WebApplication app)
{
    using var serviceScope = app.Services.CreateScope();
    var databaseContext = serviceScope.ServiceProvider.GetRequiredService<OrderDataContext>();

    if (databaseContext.Database.GetPendingMigrations().Any())
    {
        databaseContext.Database.Migrate();
    }
}