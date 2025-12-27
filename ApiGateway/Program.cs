using Microsoft.AspNetCore.Http.Features;

var webAppBuilder = WebApplication.CreateBuilder(args);

webAppBuilder.Services.AddControllers();
webAppBuilder.Services.AddHttpClient();
webAppBuilder.Services.AddEndpointsApiExplorer();
webAppBuilder.Services.AddSwaggerGen(swaggerOptions =>
{
    swaggerOptions.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo 
    { 
        Title = "Gateway API for Online Store", 
        Version = "v1",
        Description = "API Gateway for online shopping"
    });
});

webAppBuilder.Services.AddCors(corsOptions =>
{
    corsOptions.AddPolicy("PermitAll", policyBuilder =>
    {
        policyBuilder.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

webAppBuilder.Services.Configure<MicroserviceAddresses>(webAppBuilder.Configuration.GetSection("Services"));

var application = webAppBuilder.Build();

if (application.Environment.IsDevelopment())
{
    application.UseSwagger();
    application.UseSwaggerUI(uiOptions =>
    {
        uiOptions.SwaggerEndpoint("/swagger/v1/swagger.json", "API Gateway for Online Store v1");
        uiOptions.RoutePrefix = string.Empty;
    });
}

application.UseCors("PermitAll");
application.UseRouting();
application.MapControllers();

application.MapGet("/health", () => Results.Ok(new { Status = "OK", Timestamp = DateTime.UtcNow }));

application.Run();

public class MicroserviceAddresses
{
    public string PaymentService { get; set; } = "http://localhost:8001";
    public string OrderService { get; set; } = "http://localhost:8002";
}