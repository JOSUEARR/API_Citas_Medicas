using ReservasCitas.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApi.Services.Interfaces
{
    public interface IServicioService
    {
        Task<IEnumerable<Servicio>> ObtenerTodosAsync();
        Task<Servicio> ObtenerPorIdAsync(int id);
        Task<Servicio> CrearAsync(Servicio servicio);
        Task<bool> ActualizarAsync(Servicio servicio);
        Task<bool> EliminarAsync(int id);
    }
}
