using ReservasCitas.Models;
using System.Data.SqlClient;
using WebApi.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace WebApi.Services.Implementation
{
    public class CitaService : ICitaService
    {
        private readonly string _connectionString;

        public CitaService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DatabaseConnection");
            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new InvalidOperationException("La cadena de conexión no puede ser nula.");
            }
        }

        public async Task<IEnumerable<Cita>> ObtenerTodosAsync()
        {
            List<Cita> citas = new();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = @"SELECT id_cita, id_usuario, id_servicio, fecha, estado 
                                 FROM citas";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            citas.Add(new Cita
                            {
                                IdCita = reader.GetInt32(0),
                                IdUsuario = reader.GetInt32(1),
                                IdServicio = reader.GetInt32(2),
                                Fecha = reader.GetDateTime(3),
                                Estado = reader.GetString(4)
                            });
                        }
                    }
                }
            }

            return citas;
        }

        public async Task<Cita> ObtenerPorIdAsync(int id)
        {
            Cita cita = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = @"SELECT id_cita, id_usuario, id_servicio, fecha, estado 
                                 FROM citas WHERE id_cita = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            cita = new Cita
                            {
                                IdCita = reader.GetInt32(0),
                                IdUsuario = reader.GetInt32(1),
                                IdServicio = reader.GetInt32(2),
                                Fecha = reader.GetDateTime(3),
                                Estado = reader.GetString(4)
                            };
                        }
                    }
                }
            }

            return cita;
        }

        public async Task<Cita> CrearAsync(Cita cita)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = @"
                    INSERT INTO citas (id_usuario, id_servicio, fecha, estado)
                    OUTPUT INSERTED.id_cita
                    VALUES (@id_usuario, @id_servicio, @fecha, @estado)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_usuario", cita.IdUsuario);
                    cmd.Parameters.AddWithValue("@id_servicio", cita.IdServicio);
                    cmd.Parameters.AddWithValue("@fecha", cita.Fecha);
                    cmd.Parameters.AddWithValue("@estado", cita.Estado ?? "pendiente");

                    cita.IdCita = (int)await cmd.ExecuteScalarAsync();
                }
            }

            return cita;
        }

        public async Task<bool> ActualizarAsync(Cita cita)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = @"
                    UPDATE citas
                    SET id_usuario = @id_usuario,
                        id_servicio = @id_servicio,
                        fecha = @fecha,
                        estado = @estado
                    WHERE id_cita = @id_cita";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_usuario", cita.IdUsuario);
                    cmd.Parameters.AddWithValue("@id_servicio", cita.IdServicio);
                    cmd.Parameters.AddWithValue("@fecha", cita.Fecha);
                    cmd.Parameters.AddWithValue("@estado", cita.Estado);
                    cmd.Parameters.AddWithValue("@id_cita", cita.IdCita);

                    int rows = await cmd.ExecuteNonQueryAsync();
                    return rows > 0;
                }
            }
        }

        public async Task<bool> EliminarAsync(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = "DELETE FROM citas WHERE id_cita = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    int rows = await cmd.ExecuteNonQueryAsync();

                    return rows > 0;
                }
            }
        }
    }
}
