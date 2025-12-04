using Microsoft.AspNetCore.Mvc;
using ReservasCitas.Models;
using WebApi.Services.Interfaces;

namespace ReservasCitas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProveedoresController : ControllerBase
    {
        private readonly IProveedorService _service;

        public ProveedoresController(IProveedorService service)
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

            var proveedor = await _service.ObtenerPorIdAsync(id);
            if (proveedor == null)
                return NotFound("El proveedor no existe.");

            return Ok(proveedor);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Proveedor proveedor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (proveedor == null)
                return BadRequest("El proveedor no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(proveedor.Nombre))
                return BadRequest("El nombre del proveedor es obligatorio.");

            if (string.IsNullOrWhiteSpace(proveedor.Tipo))
                return BadRequest("El tipo del proveedor es obligatorio.");

            if (string.IsNullOrWhiteSpace(proveedor.Telefono))
                return BadRequest("El teléfono es obligatorio.");

            var nuevo = await _service.CrearAsync(proveedor);
            return Ok(nuevo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Proveedor proveedor)
        {
            if (id <= 0)
                return BadRequest("El ID debe ser válido.");

            if (proveedor == null)
                return BadRequest("Los datos del proveedor son obligatorios.");

            if (string.IsNullOrWhiteSpace(proveedor.Nombre))
                return BadRequest("El nombre del proveedor es obligatorio.");

            if (string.IsNullOrWhiteSpace(proveedor.Tipo))
                return BadRequest("El tipo del proveedor es obligatorio.");

            if (string.IsNullOrWhiteSpace(proveedor.Telefono))
                return BadRequest("El teléfono es obligatorio.");

            proveedor.IdProveedor = id;

            var actualizado = await _service.ActualizarAsync(proveedor);
            if (!actualizado)
                return NotFound("El proveedor no existe.");

            return Ok("Proveedor actualizado correctamente.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("El ID debe ser válido.");

            var eliminado = await _service.EliminarAsync(id);
            if (!eliminado)
                return NotFound("El proveedor no existe.");

            return Ok("Proveedor eliminado correctamente.");
        }
    }
}
