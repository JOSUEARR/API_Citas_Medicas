using ReservasCitas.Models;
using ReservasCitas.Services;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace WebApi.Services.Implementation
{
    public class UsuarioService : IUsuarioService
    {
        private readonly string _connectionString;

        public UsuarioService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DatabaseConnection");
            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new InvalidOperationException("La cadena de conexión no puede ser nula.");
            }
        }

        public async Task<IEnumerable<Usuario>> ObtenerTodosAsync()
        {
            List<Usuario> usuarios = new();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = @"SELECT id_usuario, nombre, email, telefono 
                                 FROM usuarios";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            usuarios.Add(new Usuario
                            {
                                IdUsuario = reader.GetInt32(0),
                                Nombre = reader.GetString(1),
                                Email = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Telefono = reader.IsDBNull(3) ? null : reader.GetString(3)
                            });
                        }
                    }
                }
            }

            return usuarios;
        }

        public async Task<Usuario> ObtenerPorIdAsync(int id)
        {
            Usuario usuario = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = @"SELECT id_usuario, nombre, email, telefono
                                 FROM usuarios
                                 WHERE id_usuario = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            usuario = new Usuario
                            {
                                IdUsuario = reader.GetInt32(0),
                                Nombre = reader.GetString(1),
                                Email = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Telefono = reader.IsDBNull(3) ? null : reader.GetString(3)
                            };
                        }
                    }
                }
            }

            return usuario;
        }

        public async Task<Usuario> CrearAsync(Usuario usuario)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = @"
                    INSERT INTO usuarios (nombre, email, telefono)
                    OUTPUT INSERTED.id_usuario
                    VALUES (@nombre, @email, @telefono)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@email", (object?)usuario.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@telefono", (object?)usuario.Telefono ?? DBNull.Value);

                    usuario.IdUsuario = (int)await cmd.ExecuteScalarAsync();
                }
            }

            return usuario;
        }

        public async Task<bool> ActualizarAsync(Usuario usuario)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = @"
                    UPDATE usuarios
                    SET nombre = @nombre,
                        email = @email,
                        telefono = @telefono
                    WHERE id_usuario = @id_usuario";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_usuario", usuario.IdUsuario);
                    cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@email", (object?)usuario.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@telefono", (object?)usuario.Telefono ?? DBNull.Value);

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

                string query = @"DELETE FROM usuarios WHERE id_usuario = @id";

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
