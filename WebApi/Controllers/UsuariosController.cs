using Microsoft.AspNetCore.Mvc;
using ReservasCitas.Models;
using ReservasCitas.Services;

namespace ReservasCitas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuariosController(IUsuarioService service)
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

            var usuario = await _service.ObtenerPorIdAsync(id);
            if (usuario == null)
                return NotFound("El usuario no existe.");

            return Ok(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Usuario usuario)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (usuario == null)
                return BadRequest("El usuario no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(usuario.Nombre))
                return BadRequest("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario.Email))
                return BadRequest("El email es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario.Telefono))
                return BadRequest("El teléfono es obligatorio.");

            var nuevo = await _service.CrearAsync(usuario);
            return Ok(nuevo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Usuario usuario)
        {
            if (id <= 0)
                return BadRequest("El ID debe ser válido.");

            if (usuario == null)
                return BadRequest("Los datos del usuario son obligatorios.");

            if (string.IsNullOrWhiteSpace(usuario.Nombre))
                return BadRequest("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario.Email))
                return BadRequest("El email es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario.Telefono))
                return BadRequest("El teléfono es obligatorio.");

            usuario.IdUsuario = id;

            var actualizado = await _service.ActualizarAsync(usuario);
            if (!actualizado)
                return NotFound("El usuario no existe.");

            return Ok("Usuario actualizado correctamente.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("El ID debe ser válido.");

            var eliminado = await _service.EliminarAsync(id);
            if (!eliminado)
                return NotFound("El usuario no existe.");

            return Ok("Usuario eliminado correctamente.");
        }
    }
}
