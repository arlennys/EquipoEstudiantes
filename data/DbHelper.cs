using Microsoft.Data.SqlClient;
using Grupo12.Models;

namespace Grupo12.Data;

public class DbHelper
{
    private readonly string _connectionString;

    public DbHelper(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("cadena de conexion no encontrada");
    }

     public async Task<List<Equipo>> GetEquipoAsync()//esto e sun metodo publico el cual es asincrono donde es retornable un grupo de estudiate y async task<t> nos permite utilizar await dentro
    {
        const string sql = "SELECT id, nombre, apellido, FechaCreacion, cantidad_jagadores FROM Equipo ORDER BY id";//la consulta sql que se va a ejecutar 
        var lista = new List<Equipo>();//aqui  se guardaran los resultados 
        using var conn = new SqlConnection(_connectionString);//crea una conexion asegurando un disponse() donde al terminar cierra la conexion
        using var cmd = new SqlCommand(sql, conn);//crea una asociacion a la conexion
        await conn.OpenAsync();//abre una conexion de una forma asicrona
        using var r = await cmd.ExecuteReaderAsync();//aqui se ejecuta la consulta y con el sqldataReader se recojen los fill o archivos
        while (await r.ReadAsync())//lee todas las filas de las columnas
        {
            lista.Add(new Equipo//aqui se crea un nuevo estudiante utilizando un mapeo  cada columna por indice
            {
                id = r.GetInt32(0),
				nombre = r.GetString(1),//segunda columna
                apellido = r.GetString(2),
                FechaCreacion = DateOnly.FromDateTime(r.GetDateTime(3)),
                cantidad_jugadores = r.GetInt32(4)
                        
            });
        }
        return lista;//aqui se devuelve toda la lista completa al lamarlo
    }

    //aqui se obtiene un estudiante por id y hacemos lo mismo que hicimos en la cosultas por dactos completos
    public async Task<Equipo?> GetEquipoAsync(int id)
    {
        using var conn = new SqlConnection(_connectionString);

        const string sql = "SELECT id, nombre, apellido, FechaCreacion,  cantidad_jugadores FROM Equipo WHERE Id=@id";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);//anade el  valor del parametro
        await conn.OpenAsync();
        using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;//aqui si no ay filas devuelve un null
        return new Equipo//aqui se devuelve un mapeo
        {
            id = r.GetInt32(0),
            nombre = r.GetString(1),
            apellido = r.GetString(2),
            FechaCreacion =DateOnly.FromDateTime(r.GetDateTime(3)),
            cantidad_jugadores = r.GetInt32(4)

        };
    }
    //aqui es para crear un estudiante 
    public async Task<int> CreateEquipoAsync(Equipo e)
    {

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"INSERT INTO Equipo (nombre, apellido, FechaCreacion, cantidad_jugadore) 
                             OUTPUT INSERTED.Id VALUES (@n,@a,@fc,@cj)";//el Output devuelve  el id recien insertado, el @n,a,ed,em anade un parametro para cada campo con un addwittvalur
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@n", e.nombre);
        cmd.Parameters.AddWithValue("@a", e.apellido);
        cmd.Parameters.AddWithValue("@fc", e.FechaCreacion);
        cmd.Parameters.AddWithValue("@cj", e.cantidad_jugadores);

        int id = (int)await cmd.ExecuteScalarAsync();//ejecuta la intruccion y devuelve la primera columna 
       //async abarca una tarea asicrona
        return id;//devuelve el id insertado
    }
    public async Task<bool> UpdateEquipoAsync(int id, Equipo e)
    {
        const string sql = "UPDATE Equipo SET id=@i, nombre=@n, apellido=@a, FechaCreacion=@fc, cantidad_jugadore=@cj WHERE Id=@id";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@n", e.nombre);
        cmd.Parameters.AddWithValue("@a", e.apellido);
        cmd.Parameters.AddWithValue("@fc", e.FechaCreacion);
        cmd.Parameters.AddWithValue("@cj", e.cantidad_jugadores);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;//ejecuta la intruccion y devuelve el nuero de filas afectadas, 
                                                    //retorna true si se afecto al menos una fila, asi se menciona si esta actualizacion se realizo
    }
    //aqui ya se borra un registro igual como utilizando el mismo metodo que se uso en update
    //se ejecuta delete parametizado y se devuelve true si se borro al menos una fila
    public async Task<bool> DeleteEquipoAsync(int id)
    {

        const string sql = "DELETE FROM Equipo WHERE id=@id";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

}