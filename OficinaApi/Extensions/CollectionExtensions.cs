using Microsoft.Data.SqlClient;
using static OficinaApi.Data.OficinaContext;

namespace OficinaApi.Extensions;

public static class CollectionExtensions
{
    public static WebApplicationBuilder AddCollectionExtensions(this WebApplicationBuilder builder)
    {
        var connectionString = "Server=VINICIUS-\\;Database=oficina;Trusted_Connection=True;TrustServerCertificate=true";

        IServiceCollection serviceCollection = builder.Services.AddScoped<GetConnection>(sp =>
        async () =>
        {
            var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            return connection;

        });
        return builder;
    }
}
