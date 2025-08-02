using MongoDB.Driver;
using DisasterMgmtSystem.Models;
using Microsoft.Extensions.Configuration;

namespace DisasterMgmtSystem.Data
{
    public class MongoDBContext
    {
        private readonly IMongoDatabase _database;

        public MongoDBContext(IConfiguration config)
        {
            var connectionString = config.GetSection("MongoDBSettings:ConnectionString").Value;
            var databaseName = config.GetSection("MongoDBSettings:DatabaseName").Value;

            if (string.IsNullOrEmpty(connectionString))
                throw new ArgumentNullException(nameof(connectionString), "MongoDB connection string is null.");

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<User> Users => _database.GetCollection<User>("Users");
        public IMongoCollection<Disaster> Disasters => _database.GetCollection<Disaster>("Disasters");
        public IMongoCollection<Volunteer> Volunteers => _database.GetCollection<Volunteer>("Volunteers");
    }
}
