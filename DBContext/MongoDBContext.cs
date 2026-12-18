using Microsoft.Extensions.Options;
using MongoDB.Driver;
using studio_portal_apis.Settings;

namespace studio_portal_apis.DBContext
{
    public class MongoDBContext
    {
        private readonly IMongoDatabase _database;
        private readonly IConfiguration _configuration;

        public MongoDBContext(
            IMongoClient client,
            IOptions<MongoDbSettings> settings,
            IConfiguration configuration)
        {
            _configuration = configuration;

            var databaseName = settings.Value.DatabaseName;

            if (string.IsNullOrWhiteSpace(databaseName))
            {
                throw new InvalidOperationException(
                    "MongoDB database name is missing.");
            }

            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<T> GetUsersCollection<T>()
        {
            var collectionName =
                _configuration["CollectionSettings:UsersCollection"]
                ?? "UsersCollection";

            return _database.GetCollection<T>(collectionName);
        }

        public IMongoCollection<T> GetLoginHistoryCollection<T>()
        {
            var collectionName =
                _configuration["CollectionSettings:UserLoginHistoryCollection"]
                ?? "UserLoginHistoryCollection";

            return _database.GetCollection<T>(collectionName);
        }
    }
}