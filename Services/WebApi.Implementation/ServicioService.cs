using ReservasCitas.Models;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using WebApi.Services.Interfaces;

namespace WebApi.Services.Implementation
{
    public class ServicioService : IServicioService
    {
        private readonly string _connectionString;

        public ServicioService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DatabaseConnection");
        }

        public async Task<IEnumerable<Servicio>> ObtenerTodosAsync()
        {
            var lista = new List<Servicio>();
            using var conn = new SqlConnection(_connectionString);
            string query = "SELECT id_servicio, nombre, duracion_min, precio, id_proveedor FROM servicios";
            var cmd = new SqlCommand(query, conn);
            await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new Servicio
                {
                    IdServicio = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    DuracionMin = reader.GetInt32(2),
                    Precio = reader.GetDecimal(3),
                    IdProveedor = reader.GetInt32(4)
                });
            }

            return lista;
        }

        public async Task<Servicio> ObtenerPorIdAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            string query = "SELECT id_servicio, nombre, duracion_min, precio, id_proveedor FROM servicios WHERE id_servicio = @id";
            var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Servicio
                {
                    IdServicio = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    DuracionMin = reader.GetInt32(2),
                    Precio = reader.GetDecimal(3),
                    IdProveedor = reader.GetInt32(4)
                };
            }

            return null;
        }

        public async Task<Servicio> CrearAsync(Servicio servicio)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            string checkProveedor = "SELECT COUNT(*) FROM proveedores WHERE id_proveedor = @id";
            using var cmdCheck = new SqlCommand(checkProveedor, conn);
            cmdCheck.Parameters.AddWithValue("@id", servicio.IdProveedor);
            int count = (int)await cmdCheck.ExecuteScalarAsync();
            if (count == 0)
                throw new InvalidOperationException($"No existe el proveedor con Id {servicio.IdProveedor}.");

            string query = @"INSERT INTO servicios (nombre, duracion_min, precio, id_proveedor)
                             VALUES (@nombre, @duracion, @precio, @idProveedor);
                             SELECT SCOPE_IDENTITY();";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@nombre", servicio.Nombre);
            cmd.Parameters.AddWithValue("@duracion", servicio.DuracionMin);
            cmd.Parameters.AddWithValue("@precio", servicio.Precio);
            cmd.Parameters.AddWithValue("@idProveedor", servicio.IdProveedor);

            var id = await cmd.ExecuteScalarAsync();
            servicio.IdServicio = Convert.ToInt32(id);

            return servicio;
        }

        public async Task<bool> ActualizarAsync(Servicio servicio)
        {
            using var conn = new SqlConnection(_connectionString);
            string query = @"UPDATE servicios
                             SET nombre = @nombre, duracion_min = @duracion, precio = @precio, id_proveedor = @idProveedor
                             WHERE id_servicio = @id";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", servicio.IdServicio);
            cmd.Parameters.AddWithValue("@nombre", servicio.Nombre);
            cmd.Parameters.AddWithValue("@duracion", servicio.DuracionMin);
            cmd.Parameters.AddWithValue("@precio", servicio.Precio);
            cmd.Parameters.AddWithValue("@idProveedor", servicio.IdProveedor);

            await conn.OpenAsync();
            try
            {
                int rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException("No se puede actualizar el servicio porque el proveedor no existe.", ex);
            }
        }

        public async Task<bool> EliminarAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            string query = "DELETE FROM servicios WHERE id_servicio = @id";
            var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            await conn.OpenAsync();
            try
            {
                int rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException("No se puede eliminar el servicio porque hay citas asociadas.", ex);
            }
        }
    }
}
