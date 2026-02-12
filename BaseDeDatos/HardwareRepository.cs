using InventarioIT.Models;
using InventarioIT.Data;
using MongoDB.Driver;
using System.Collections.Generic;

namespace InventarioIT.Repositories
{
    public class HardwareRepository
    {
        private readonly IMongoCollection<Hardware> _collection;

        public HardwareRepository()
        {
            var db = MongoContext.GetDatabase();
            _collection = db.GetCollection<Hardware>("Activos");
        }

        public void Create(Hardware item) => _collection.InsertOne(item);

        public List<Hardware> GetAll() => _collection.Find(_ => true).ToList();

        public void Update(string id, Hardware item) =>
            _collection.ReplaceOne(x => x.Id == id, item);

        public void Delete(string id) => _collection.DeleteOne(x => x.Id == id);
    }
}