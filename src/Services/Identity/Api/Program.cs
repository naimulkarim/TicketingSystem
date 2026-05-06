// Identity service — Duende IdentityServer 6 (or swap for Keycloak)
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddIdentityServer(opts =>
{
    opts.Events.RaiseErrorEvents = true;
    opts.Events.RaiseSuccessEvents = true;
})
.AddInMemoryApiScopes(IdentityConfig.ApiScopes)
.AddInMemoryClients(IdentityConfig.Clients)
.AddInMemoryApiResources(IdentityConfig.ApiResources)
.AddDeveloperSigningCredential(); // Replace with real cert in production

builder.Services.AddControllers();
builder.Services.AddHealthChecks();

var app = builder.Build();
app.UseIdentityServer();
app.MapHealthChecks("/health");
app.Run();
