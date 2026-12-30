using Microsoft.Data.SqlClient;
using NeuroHealthDesktop.Dominio;
using NeuroHealthDesktop.Interfaces;

namespace NeuroHealthDesktop.Repositorios;

public sealed class RepositorioObservaciones(string cadenaConexion) : IRepositorioObservaciones
{
    public void Agregar(Observacion nota)
    {
        using var db = new SqlConnection(cadenaConexion);
        using var cmd = new SqlCommand("""
            INSERT INTO dbo.Observaciones (DniPaciente, Fecha, Texto)
            OUTPUT INSERTED.Id VALUES (@dni, @fecha, @texto)
            """, db);
        cmd.Parameters.AddWithValue("@dni", nota.DniPaciente);
        cmd.Parameters.Add("@fecha", System.Data.SqlDbType.DateTime2).Value = nota.Fecha;
        cmd.Parameters.AddWithValue("@texto", nota.Texto);
        db.Open();
        nota.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public List<Observacion> ObtenerTodas() => Consultar(null);
    public List<Observacion> ObtenerPorDniPaciente(long dni) => Consultar(dni);

    private List<Observacion> Consultar(long? dni)
    {
        using var db = new SqlConnection(cadenaConexion);
        using var cmd = new SqlCommand("""
            SELECT Id, DniPaciente, Fecha, Texto FROM dbo.Observaciones
            WHERE @dni IS NULL OR DniPaciente = @dni ORDER BY Fecha DESC, Id DESC
            """, db);
        cmd.Parameters.Add("@dni", System.Data.SqlDbType.BigInt).Value = (object?)dni ?? DBNull.Value;
        db.Open();
        using var reader = cmd.ExecuteReader();
        var notas = new List<Observacion>();
        while (reader.Read())
            notas.Add(new Observacion(reader.GetInt32(0), reader.GetInt64(1),
                reader.GetDateTime(2), reader.GetString(3)));
        return notas;
    }
}
