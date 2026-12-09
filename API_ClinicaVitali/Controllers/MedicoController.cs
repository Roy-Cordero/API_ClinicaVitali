using API_ClinicaVitali.Modelo;
using API_ClinicaVitali.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace API_ClinicaVitali.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MedicoController : ControllerBase
    {
        private readonly MedicoService _servicio;

        public MedicoController(MedicoService servicio)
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
            var medico = _servicio.ObtenerPorId(id);

            if (medico == null)
                return NotFound("Médico no encontrado");

            return Ok(medico);
        }

        [HttpPost]
        public IActionResult Crear(Medico medico)
        {
            var nuevo = _servicio.Crear(medico);
            return Ok(nuevo);
        }

        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, MedicoActualizarDto datos)
        {
            var medico = _servicio.ObtenerPorId(id);

            if (medico == null)
                return NotFound("Médico no encontrado");

            if (datos.Nombre != null) medico.Nombre = datos.Nombre;
            if (datos.CedulaProfesional != null) medico.CedulaProfesional = datos.CedulaProfesional;
            if (datos.Especialidad != null) medico.Especialidad = datos.Especialidad;
            if (datos.Telefono != null) medico.Telefono = datos.Telefono;
            if (datos.Correo != null) medico.Correo = datos.Correo;
            if (datos.HorarioConsulta != null) medico.HorarioConsulta = datos.HorarioConsulta;
            if (datos.Estado != null) medico.Estado = datos.Estado;

            var medicos = _servicio.ObtenerTodos();
            medicos.RemoveAll(m => m.Id == id);
            medicos.Add(medico);
            _servicio.GuardarCambios(medicos);

            return Ok(medico);
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            if (!_servicio.Eliminar(id))
                return NotFound("Médico no encontrado");

            return Ok("Médico eliminado correctamente");
        }
    }

    public class MedicoActualizarDto
    {
        public string? Nombre { get; set; }
        public string? CedulaProfesional { get; set; }
        public string? Especialidad { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string? HorarioConsulta { get; set; }
        public string? Estado { get; set; }
    }
}
