using Duende.IdentityServer.Models;

public static class IdentityConfig
{
    public static IEnumerable<ApiScope> ApiScopes => new[]
    {
        new ApiScope("booking-api", "Booking Service"),
        new ApiScope("eventcatalog-api", "Event Catalog Service"),
        new ApiScope("payment-api", "Payment Service"),
    };

    public static IEnumerable<ApiResource> ApiResources => new[]
    {
        new ApiResource("booking-api"),
        new ApiResource("eventcatalog-api"),
        new ApiResource("payment-api"),
    };

    public static IEnumerable<Client> Clients => new[]
    {
        // Angular SPA — PKCE flow
        new Client
        {
            ClientId = "angular-spa",
            ClientName = "TicketingSystem Angular App",
            AllowedGrantTypes = GrantTypes.Code,
            RequirePkce = true,
            RequireClientSecret = false,
            RedirectUris = { "http://localhost:4200/auth/callback" },
            PostLogoutRedirectUris = { "http://localhost:4200" },
            AllowedCorsOrigins = { "http://localhost:4200" },
            AllowedScopes = { "openid", "profile", "email",
                "booking-api", "eventcatalog-api" },
            AccessTokenLifetime = 3600,
        },

        // Machine-to-machine (services calling each other)
        new Client
        {
            ClientId = "m2m-client",
            ClientSecrets = { new Secret("m2m-secret".Sha256()) },
            AllowedGrantTypes = GrantTypes.ClientCredentials,
            AllowedScopes = { "booking-api", "payment-api", "eventcatalog-api" }
        }
    };
}
