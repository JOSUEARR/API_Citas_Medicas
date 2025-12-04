using ReservasCitas.Models;
using System.Data.SqlClient;
using WebApi.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace WebApi.Services.Implementation
{
    public class ProveedorService : IProveedorService
    {
        private readonly string _connectionString;

        public ProveedorService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DatabaseConnection");
            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new InvalidOperationException("La cadena de conexión no puede ser nula.");
            }
        }

        public async Task<IEnumerable<Proveedor>> ObtenerTodosAsync()
        {
            List<Proveedor> proveedores = new();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = @"SELECT id_proveedor, nombre, tipo, telefono 
                                 FROM proveedores";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            proveedores.Add(new Proveedor
                            {
                                IdProveedor = reader.GetInt32(0),
                                Nombre = reader.GetString(1),
                                Tipo = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Telefono = reader.IsDBNull(3) ? null : reader.GetString(3)
                            });
                        }
                    }
                }
            }

            return proveedores;
        }

        public async Task<Proveedor> ObtenerPorIdAsync(int id)
        {
            Proveedor proveedor = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = @"SELECT id_proveedor, nombre, tipo, telefono
                                 FROM proveedores
                                 WHERE id_proveedor = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            proveedor = new Proveedor
                            {
                                IdProveedor = reader.GetInt32(0),
                                Nombre = reader.GetString(1),
                                Tipo = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Telefono = reader.IsDBNull(3) ? null : reader.GetString(3)
                            };
                        }
                    }
                }
            }

            return proveedor;
        }

        public async Task<Proveedor> CrearAsync(Proveedor proveedor)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = @"
                    INSERT INTO proveedores (nombre, tipo, telefono)
                    OUTPUT INSERTED.id_proveedor
                    VALUES (@nombre, @tipo, @telefono)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", proveedor.Nombre);
                    cmd.Parameters.AddWithValue("@tipo", (object?)proveedor.Tipo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@telefono", (object?)proveedor.Telefono ?? DBNull.Value);

                    proveedor.IdProveedor = (int)await cmd.ExecuteScalarAsync();
                }
            }

            return proveedor;
        }

        public async Task<bool> ActualizarAsync(Proveedor proveedor)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = @"
                    UPDATE proveedores
                    SET nombre = @nombre,
                        tipo = @tipo,
                        telefono = @telefono
                    WHERE id_proveedor = @id_proveedor";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_proveedor", proveedor.IdProveedor);
                    cmd.Parameters.AddWithValue("@nombre", proveedor.Nombre);
                    cmd.Parameters.AddWithValue("@tipo", (object?)proveedor.Tipo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@telefono", (object?)proveedor.Telefono ?? DBNull.Value);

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

                string query = "DELETE FROM proveedores WHERE id_proveedor = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    try
                    {
                        int rows = await cmd.ExecuteNonQueryAsync();
                        return rows > 0;
                    }
                    catch (SqlException ex) when (ex.Number == 547) 
                    {
                        throw new InvalidOperationException(
                            "No se puede eliminar el proveedor porque tiene registros asociados.",
                            ex
                        );
                    }
                }
            }
        }
    }
}
