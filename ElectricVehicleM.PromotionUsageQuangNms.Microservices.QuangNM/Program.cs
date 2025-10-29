using ElectricVehicleM.PromotionUsageQuangNms.Microservices.QuangNM.Consumer;
using MassTransit;

var builder = WebApplication.CreateBuilder(args);
Console.WriteLine("=== PromotionUsageQuangNms Microservice Started ===");


builder.Logging.ClearProviders().AddConsole();
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<PromotionQuangNmMicroserviceConsumer>();
    x.AddBus(provider => Bus.Factory.CreateUsingRabbitMq(cfg =>
    {
        cfg.Host(new Uri("rabbitmq://localhost"), h =>
        {
            h.Username("guest");
            h.Password("guest");
        });
        cfg.ReceiveEndpoint("promotionQueue", ep =>
        {
            ep.PrefetchCount = 16;
            ep.UseMessageRetry(r => r.Interval(2, 100));
            ep.ConfigureConsumer<PromotionQuangNmMicroserviceConsumer>(provider);
        });
    }));
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
