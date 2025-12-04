using Microsoft.AspNetCore.Mvc;
using ReservasCitas.Models;
using WebApi.Services.Interfaces;

namespace ReservasCitas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitasController : ControllerBase
    {
        private readonly ICitaService _service;

        public CitasController(ICitaService service)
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

            var cita = await _service.ObtenerPorIdAsync(id);
            if (cita == null)
                return NotFound("La cita no existe.");

            return Ok(cita);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Cita cita)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (cita == null)
                return BadRequest("La cita no puede ser nula.");

            if (cita.IdUsuario <= 0)
                return BadRequest("El Id del Usuario es obligatorio.");

            if (cita.IdServicio <= 0)
                return BadRequest("El Id del Servicio es obligatorio.");

            if (cita.Fecha < DateTime.Now)
                return BadRequest("No se puede registrar una cita en una fecha pasada.");

            if (string.IsNullOrWhiteSpace(cita.Estado))
                cita.Estado = "pendiente";

            var nuevo = await _service.CrearAsync(cita);
            return Ok(nuevo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Cita cita)
        {
            if (id <= 0)
                return BadRequest("El ID debe ser válido.");

            if (cita == null)
                return BadRequest("Los datos de la cita son obligatorios.");

            if (cita.IdUsuario <= 0)
                return BadRequest("El Id del Usuario es obligatorio.");

            if (cita.IdServicio <= 0)
                return BadRequest("El Id del Servicio es obligatorio.");

            if (cita.Fecha < DateTime.Now)
                return BadRequest("La fecha de la cita no puede ser pasada.");

            cita.IdCita = id;

            var actualizado = await _service.ActualizarAsync(cita);
            if (!actualizado)
                return NotFound("La cita no existe.");

            return Ok("Cita actualizada correctamente.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("El ID debe ser válido.");

            var eliminado = await _service.EliminarAsync(id);
            if (!eliminado)
                return NotFound("La cita no existe.");

            return Ok("Cita eliminada correctamente.");
        }
    }
}

