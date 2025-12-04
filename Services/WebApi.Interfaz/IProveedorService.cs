using ReservasCitas.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApi.Services.Interfaces
{
    public interface IProveedorService
    {
        Task<IEnumerable<Proveedor>> ObtenerTodosAsync();
        Task<Proveedor> ObtenerPorIdAsync(int id);
        Task<Proveedor> CrearAsync(Proveedor proveedor);
        Task<bool> ActualizarAsync(Proveedor proveedor);
        Task<bool> EliminarAsync(int id);
    }
}
