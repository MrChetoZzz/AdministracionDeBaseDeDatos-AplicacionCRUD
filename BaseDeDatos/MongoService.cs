using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq; // Necesario para .ToList()

public class MongoService
{
    private readonly IMongoCollection<Incidencia> _coleccion;

    public MongoService()
    {
        // Conexión local
        var client = new MongoClient("mongodb://localhost:27017");
        var database = client.GetDatabase("RH_Expedientes_DB");
        _coleccion = database.GetCollection<Incidencia>("Documentos_Incidencias");
    }

    // CREATE
    public void Insertar(Incidencia incidencia) => _coleccion.InsertOne(incidencia);

    // READ
    // Nota: Usamos Builders para que el filtro sea más explícito
    public List<Incidencia> ConsultarTodo() => _coleccion.Find(Builders<Incidencia>.Filter.Empty).ToList();

    // UPDATE
    public void Actualizar(string id, Incidencia incidencia) =>
        _coleccion.ReplaceOne(x => x.Id == id, incidencia);

    // DELETE
    public void Eliminar(string id) => _coleccion.DeleteOne(x => x.Id == id);
}