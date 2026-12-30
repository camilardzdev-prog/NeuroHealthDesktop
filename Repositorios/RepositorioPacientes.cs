using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using NeuroHealthDesktop.Dominio;
using NeuroHealthDesktop.Interfaces;
using NeuroHealthDesktop.Enums;

namespace NeuroHealthDesktop.Repositorios
{
    public class RepositorioPacientes(string cadenaConexion) : IRepositorioPacientes
    {
        private Paciente CrearPacienteSegunTipo(SqlDataReader reader)
        {
            string tipo = reader["TipoPaciente"].ToString() ?? "Guardia";
            Paciente paciente = (tipo == "Pediatrico") ? new PacientePediatrico() : new PacienteGuardia();

            paciente.Dni = Convert.ToInt64(reader["Dni"]);
            paciente.Nombre = reader["NombreApellido"].ToString() ?? "";
            paciente.Edad = Convert.ToInt32(reader["Edad"]);

            if (paciente is PacientePediatrico pp)
            {
                pp.AdultoResponsable = reader["AdultoResponsable"]?.ToString();
            }
            else if (paciente is PacienteGuardia pg)
            {
                object valorCamilla = reader["RequiereCamilla"];
                pg.RequiereCamilla = (valorCamilla != DBNull.Value) ? (bool?)Convert.ToBoolean(valorCamilla) : null;
            }

            paciente.Signos = new SignosVitales(
                Convert.ToInt32(reader["Pulso"]),
                Convert.ToDecimal(reader["Temperatura"]),
                reader["Presion"].ToString() ?? "120/80",
                Convert.ToInt32(reader["Saturacion"]),
                Convert.ToInt32(reader["Dolor"])
            );

            paciente.NivelUrgencia = Enum.Parse<NivelUrgencia>(reader["Nivel"].ToString() ?? "SinEvaluar");
            paciente.Motivo = Enum.Parse<MotivoConsulta>(reader["Motivo"].ToString() ?? "Otro");
            paciente.FechaIngreso = Convert.ToDateTime(reader["FechaIngreso"]);

            return paciente;
        }

        public Paciente? BuscarPorDni(long dni)
        {
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                string query = @"SELECT IdPaciente, TipoPaciente, Dni, NombreApellido, Edad, Motivo,
                         Pulso, Temperatura, Presion, Saturacion, Dolor, FechaIngreso, Nivel,
                         RequiereCamilla, AdultoResponsable
                         FROM dbo.Pacientes WHERE Dni = @Dni";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Dni", dni);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return CrearPacienteSegunTipo(reader);
                    }
                }
            }
            return null;
        }

        public List<Paciente> ObtenerTodos()
        {
            List<Paciente> lista = new List<Paciente>();
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                string query = @"SELECT IdPaciente, TipoPaciente, Dni, NombreApellido, Edad, Motivo,
                         Pulso, Temperatura, Presion, Saturacion, Dolor, FechaIngreso, Nivel,
                         RequiereCamilla, AdultoResponsable
                         FROM dbo.Pacientes ORDER BY FechaIngreso, IdPaciente";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(CrearPacienteSegunTipo(reader));
                    }
                }
            }
            return lista;
        }

        public void Agregar(Paciente paciente)
        {
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                string tipo = (paciente is PacientePediatrico) ? "Pediatrico" : "Guardia";

                string query = @"INSERT INTO dbo.Pacientes
            (TipoPaciente, Dni, NombreApellido, Edad, Motivo, Pulso, Temperatura, Presion, Saturacion, Dolor, FechaIngreso, Nivel, RequiereCamilla, AdultoResponsable)
            VALUES
            (@Tipo, @Dni, @Nombre, @Edad, @Motivo, @Pulso, @Temp, @Presion, @Sat, @Dolor, @Fecha, @Nivel, @Camilla, @Adulto)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Tipo", tipo);
                cmd.Parameters.AddWithValue("@Dni", paciente.Dni);
                cmd.Parameters.AddWithValue("@Nombre", paciente.Nombre);
                cmd.Parameters.AddWithValue("@Edad", paciente.Edad);
                cmd.Parameters.AddWithValue("@Motivo", paciente.Motivo.ToString());
                cmd.Parameters.AddWithValue("@Pulso", paciente.Signos.Pulso);
                cmd.Parameters.AddWithValue("@Temp", paciente.Signos.Temperatura);
                cmd.Parameters.AddWithValue("@Presion", paciente.Signos.Presion);
                cmd.Parameters.AddWithValue("@Sat", paciente.Signos.Saturacion);
                cmd.Parameters.AddWithValue("@Dolor", paciente.Signos.Dolor);
                cmd.Parameters.AddWithValue("@Fecha", paciente.FechaIngreso);
                cmd.Parameters.AddWithValue("@Nivel", paciente.NivelUrgencia.ToString());

                if (paciente is PacientePediatrico pp)
                {
                    cmd.Parameters.AddWithValue("@Camilla", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Adulto", pp.AdultoResponsable ?? (object)DBNull.Value);
                }
                else
                {
                    bool requiere = (paciente is PacienteGuardia pg && pg.RequiereCamilla.HasValue) ? pg.RequiereCamilla.Value : false;
                    cmd.Parameters.AddWithValue("@Camilla", requiere);
                    cmd.Parameters.AddWithValue("@Adulto", DBNull.Value);
                }

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool IntentarAdmitir(long dni, NivelUrgencia nivel)
        {
            using var conn = new SqlConnection(cadenaConexion);
            using var cmd = new SqlCommand(
                "UPDATE dbo.Pacientes SET Nivel = @Nivel WHERE Dni = @Dni AND Nivel = 'SinEvaluar'", conn);
            cmd.Parameters.AddWithValue("@Dni", dni);
            cmd.Parameters.AddWithValue("@Nivel", nivel.ToString());
            conn.Open();
            return cmd.ExecuteNonQuery() == 1;
        }

        public bool ExisteDni(long dni) => BuscarPorDni(dni) != null;
        public List<Paciente> FiltrarPorNivel(NivelUrgencia nivel) =>
            ObtenerTodos().Where(p => p.NivelUrgencia == nivel).ToList();
    }
}
