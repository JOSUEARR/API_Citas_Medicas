using Microsoft.AspNetCore.Mvc;
using ReservasCitas.Models;
using WebApi.Services.Interfaces;

namespace ReservasCitas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiciosController : ControllerBase
    {
        private readonly IServicioService _service;

        public ServiciosController(IServicioService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var lista = await _service.ObtenerTodosAsync();
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            if (id <= 0)
                return BadRequest("El ID debe ser mayor que 0.");

            var servicio = await _service.ObtenerPorIdAsync(id);
            if (servicio == null)
                return NotFound("El servicio no existe.");

            return Ok(servicio);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Servicio servicio)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (servicio == null)
                return BadRequest("El servicio no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(servicio.Nombre))
                return BadRequest("El nombre del servicio es obligatorio.");

            if (servicio.DuracionMin <= 0)
                return BadRequest("La duración debe ser mayor que 0.");

            if (servicio.Precio <= 0)
                return BadRequest("El precio debe ser mayor que 0.");

            if (servicio.IdProveedor <= 0)
                return BadRequest("El Id del Proveedor es obligatorio.");

            var nuevo = await _service.CrearAsync(servicio);
            return Ok(nuevo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Servicio servicio)
        {
            if (id <= 0)
                return BadRequest("El ID debe ser válido.");

            if (servicio == null)
                return BadRequest("Los datos del servicio son obligatorios.");

            if (string.IsNullOrWhiteSpace(servicio.Nombre))
                return BadRequest("El nombre del servicio es obligatorio.");

            if (servicio.DuracionMin <= 0)
                return BadRequest("La duración debe ser mayor que 0.");

            if (servicio.Precio <= 0)
                return BadRequest("El precio debe ser mayor que 0.");

            if (servicio.IdProveedor <= 0)
                return BadRequest("El Id del Proveedor es obligatorio.");

            servicio.IdServicio = id;

            var actualizado = await _service.ActualizarAsync(servicio);
            if (!actualizado)
                return NotFound("El servicio no existe.");

            return Ok("Servicio actualizado correctamente.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("El ID debe ser válido.");

            var eliminado = await _service.EliminarAsync(id);
            if (!eliminado)
                return NotFound("El servicio no existe.");

            return Ok("Servicio eliminado correctamente.");
        }
    }
}
