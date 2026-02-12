using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace InventarioIT.Models
{
    public class Hardware
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Codigo { get; set; }
        public string Tipo { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Estado { get; set; }
    }
}