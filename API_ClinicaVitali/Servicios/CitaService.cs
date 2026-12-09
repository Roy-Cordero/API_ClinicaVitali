using API_ClinicaVitali.Data;
using API_ClinicaVitali.Modelo;

namespace API_ClinicaVitali.Servicios
{
    public class CitaService
    {
        private readonly JsonFileService<CitaMedica> _archivo;

        public CitaService(JsonFileService<CitaMedica> archivo)
        {
            _archivo = archivo;
        }

        public List<CitaMedica> ObtenerTodos()
        {
            return _archivo.Leer();
        }

        public CitaMedica? ObtenerPorId(int id)
        {
            return _archivo.Leer()
                .FirstOrDefault(c => c.Id == id);
        }

        public CitaMedica Crear(CitaMedica cita)
        {
            var citas = _archivo.Leer();

            cita.Id = citas.Count == 0
                ? 1
                : citas.Max(c => c.Id) + 1;

            citas.Add(cita);
            _archivo.Guardar(citas);

            return cita;
        }

        public bool Eliminar(int id)
        {
            var citas = _archivo.Leer();
            var cita = citas.FirstOrDefault(c => c.Id == id);

            if (cita == null)
                return false;

            citas.Remove(cita);
            _archivo.Guardar(citas);

            return true;
        }

        public void GuardarCambios(List<CitaMedica> citas)
        {
            _archivo.Guardar(citas);
        }
    }
}