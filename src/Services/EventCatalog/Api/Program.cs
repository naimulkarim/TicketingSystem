using EventCatalog.Application;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Application.Behaviours;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<EventCatalogDbContext>(opts =>
    opts.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"),
        sql => sql.MigrationsAssembly("EventCatalog").EnableRetryOnFailure(5)));

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<CreateEventCommand>();
    cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>));
    cfg.AddOpenBehavior(typeof(LoggingBehaviour<,>));
});

builder.Services.AddValidatorsFromAssemblyContaining<CreateEventValidator>();

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", opts =>
    {
        opts.Authority = builder.Configuration["Identity:Authority"];
        opts.Audience = "eventcatalog-api";
    });
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks()
    .AddSqlServer(builder.Configuration.GetConnectionString("SqlServer")!);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<EventCatalogDbContext>().Database.MigrateAsync();

app.UseSwagger(); app.UseSwaggerUI();
app.UseAuthentication(); app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");
app.Run();
