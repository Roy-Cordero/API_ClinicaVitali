using API_ClinicaVitali.Data;
using API_ClinicaVitali.Modelo;

namespace API_ClinicaVitali.Servicios
{
    public class PacienteService
    {
        private readonly JsonFileService<Paciente> _archivo;

        public PacienteService(JsonFileService<Paciente> archivo)
        {
            _archivo = archivo;
        }

        public List<Paciente> ObtenerTodos()
        {
            return _archivo.Leer();
        }

        public Paciente? ObtenerPorId(int id)
        {
            return _archivo.Leer()
                .FirstOrDefault(p => p.Id == id);
        }

        public Paciente? ObtenerPorCedula(string cedula)
        {
            return _archivo.Leer()
                .FirstOrDefault(p => p.Cedula == cedula);
        }

        public Paciente Crear(Paciente paciente)
        {
            var pacientes = _archivo.Leer();

            paciente.Id = pacientes.Count == 0
                ? 1
                : pacientes.Max(p => p.Id) + 1;

            paciente.Fecha_Registro = DateTime.Now;

            pacientes.Add(paciente);
            _archivo.Guardar(pacientes);

            return paciente;
        }

        public bool Eliminar(int id)
        {
            var pacientes = _archivo.Leer();
            var paciente = pacientes.FirstOrDefault(p => p.Id == id);

            if (paciente == null)
                return false;

            pacientes.Remove(paciente);
            _archivo.Guardar(pacientes);

            return true;
        }

        public bool GuardarCambios(List<Paciente> pacientes)
        {
            _archivo.Guardar(pacientes);
            return true;
        }
    }
}