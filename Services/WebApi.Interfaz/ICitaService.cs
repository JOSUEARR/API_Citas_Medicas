using ReservasCitas.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApi.Services.Interfaces
{
    public interface ICitaService
    {
        Task<IEnumerable<Cita>> ObtenerTodosAsync();
        Task<Cita> ObtenerPorIdAsync(int id);
        Task<Cita> CrearAsync(Cita cita);
        Task<bool> ActualizarAsync(Cita cita);
        Task<bool> EliminarAsync(int id);
    }
}
