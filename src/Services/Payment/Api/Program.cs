using MassTransit;
using Microsoft.EntityFrameworkCore;
using Payment.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PaymentDbContext>(opts =>
    opts.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"),
        sql => sql.MigrationsAssembly("Payment").EnableRetryOnFailure(5)));

builder.Services.AddScoped<IStripeService, StripeService>();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ProcessPaymentConsumer>();
    x.SetKebabCaseEndpointNameFormatter();
    x.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMQ:Host"], "/", h =>
        {
            h.Username(builder.Configuration["RabbitMQ:Username"]!);
            h.Password(builder.Configuration["RabbitMQ:Password"]!);
        });
        cfg.ConfigureEndpoints(ctx);
    });
});

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", opts =>
    {
        opts.Authority = builder.Configuration["Identity:Authority"];
        opts.Audience = "payment-api";
    });
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddHealthChecks()
    .AddSqlServer(builder.Configuration.GetConnectionString("SqlServer")!);

var app = builder.Build();
using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<PaymentDbContext>().Database.MigrateAsync();

app.UseAuthentication(); app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");
app.Run();

// Stripe adapter (swap for real SDK)
public class StripeService : IStripeService
{
    private readonly IConfiguration _cfg;
    public StripeService(IConfiguration cfg) => _cfg = cfg;

    public async Task<string> ChargeAsync(decimal amount, string currency)
    {
        await Task.Delay(100); // simulate PSP call
        return $"pi_{Guid.NewGuid():N}";
    }
}
