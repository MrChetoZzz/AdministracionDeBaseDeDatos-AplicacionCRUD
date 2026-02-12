using MongoDB.Driver;

namespace InventarioIT.Data
{
    public class MongoContext
    {
        private static IMongoDatabase _database;
        private static readonly object _lock = new object();

        private MongoContext() { }

        public static IMongoDatabase GetDatabase()
        {
            if (_database == null)
            {
                lock (_lock)
                {
                    if (_database == null)
                    {
                        var client = new MongoClient("mongodb://localhost:27017");
                        _database = client.GetDatabase("RecursosHumanos");
                    }
                }
            }
            return _database;
        }
    }
}