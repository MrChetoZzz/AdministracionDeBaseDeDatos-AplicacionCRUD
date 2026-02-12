using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

public class Incidencia
{
    [BsonId] // Indica que este es el campo _id de MongoDB
    [BsonRepresentation(BsonType.ObjectId)] // Permite manejar el ObjectId como string en C#
    public string Id { get; set; }

    [BsonElement("EmpleadoId")]
    public string EmpleadoId { get; set; }

    [BsonElement("TipoIncidencia")]
    public string TipoIncidencia { get; set; }

    [BsonElement("Resumen")]
    public string Resumen { get; set; }

    [BsonElement("Fecha")]
    public DateTime Fecha { get; set; }
}