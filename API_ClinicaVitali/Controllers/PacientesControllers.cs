using API_ClinicaVitali.Modelo;
using API_ClinicaVitali.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace API_ClinicaVitali.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]

    public class PacienteController : ControllerBase
    {
        private readonly PacienteService _servicio;

        public PacienteController(PacienteService servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            return Ok(_servicio.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            var paciente = _servicio.ObtenerPorId(id);

            if (paciente == null)
                return NotFound("Paciente no encontrado");

            return Ok(paciente);
        }

        [HttpGet("cedula/{cedula}")]
        public IActionResult ObtenerPorCedula(string cedula)
        {
            var paciente = _servicio.ObtenerPorCedula(cedula);

            if (paciente == null)
                return NotFound("Paciente no encontrado");

            return Ok(paciente);
        }

        [HttpPost]
        public IActionResult Crear(Paciente paciente)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var nuevo = _servicio.Crear(paciente);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = nuevo.Id },
                nuevo);
        }

        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, PacienteActualizarDto datos)
        {
            var paciente = _servicio.ObtenerPorId(id);

            if (paciente == null)
                return NotFound("Paciente no encontrado");

            if (datos.Nombre != null) paciente.Nombre = datos.Nombre;
            if (datos.Cedula != null) paciente.Cedula = datos.Cedula;
            if (datos.Fecha_Nacimiento.HasValue) paciente.Fecha_Nacimiento = datos.Fecha_Nacimiento.Value;
            if (datos.Genero != null) paciente.Genero = datos.Genero;
            if (datos.Direccion != null) paciente.Direccion = datos.Direccion;
            if (datos.Telefono != null) paciente.Telefono = datos.Telefono;
            if (datos.Correo != null) paciente.Correo = datos.Correo;
            if (datos.Estado_Clinico != null) paciente.Estado_Clinico = datos.Estado_Clinico;

            var pacientes = _servicio.ObtenerTodos();
            pacientes.RemoveAll(p => p.Id == id);
            pacientes.Add(paciente);
            _servicio.GuardarCambios(pacientes);

            return Ok(paciente);
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            if (!_servicio.Eliminar(id))
                return NotFound("Paciente no encontrado");

            return Ok("Paciente eliminado correctamente");
        }
    }

    public class PacienteActualizarDto
    {
        public string? Nombre { get; set; }
        public string? Cedula { get; set; }
        public DateTime? Fecha_Nacimiento { get; set; }
        public string? Genero { get; set; }
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string? Estado_Clinico { get; set; }
    }
}
