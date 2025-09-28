using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;

namespace Sipline.Infrastructure.Cosmos
{
    public static class CosmosClientFactory
    {
        public static CosmosClient CreateCosmosClient(IConfiguration configuration)
        {
            var connectionString = configuration["Cosmos:ConnectionString"];
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("Cosmos DB connection string is missing.");
            return new CosmosClient(connectionString);
        }
    }
}
