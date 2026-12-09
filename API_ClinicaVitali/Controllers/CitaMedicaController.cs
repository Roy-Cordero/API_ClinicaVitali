using API_ClinicaVitali.Modelo;
using API_ClinicaVitali.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace API_ClinicaVitali.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CitaMedicaController : ControllerBase
    {
        private readonly CitaService _servicio;

        public CitaMedicaController(CitaService servicio)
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
            var cita = _servicio.ObtenerPorId(id);

            if (cita == null)
                return NotFound("Cita no encontrada");

            return Ok(cita);
        }

        [HttpPost]
        public IActionResult Crear(CitaMedica cita)
        {
            var nueva = _servicio.Crear(cita);
            return Ok(nueva);
        }

        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, CitaActualizarDto datos)
        {
            var cita = _servicio.ObtenerPorId(id);

            if (cita == null)
                return NotFound("Cita no encontrada");

            if (datos.Id_Paciente.HasValue) cita.Id_Paciente = datos.Id_Paciente.Value;
            if (datos.Id_Medico.HasValue) cita.Id_Medico = datos.Id_Medico.Value;
            if (datos.Fecha.HasValue) cita.Fecha = datos.Fecha.Value;
            if (datos.Hora != null) cita.Hora = datos.Hora;
            if (datos.Especialidad != null) cita.Especialidad = datos.Especialidad;
            if (datos.Estado != null) cita.Estado = datos.Estado;

            var citas = _servicio.ObtenerTodos();
            citas.RemoveAll(c => c.Id == id);
            citas.Add(cita);
            _servicio.GuardarCambios(citas);

            return Ok(cita);
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            if (!_servicio.Eliminar(id))
                return NotFound("Cita no encontrada");

            return Ok("Cita eliminada correctamente");
        }
    }

    public class CitaActualizarDto
    {
        public int? Id_Paciente { get; set; }
        public int? Id_Medico { get; set; }
        public DateTime? Fecha { get; set; }
        public string? Hora { get; set; }
        public string? Especialidad { get; set; }
        public string? Estado { get; set; }
    }
}
