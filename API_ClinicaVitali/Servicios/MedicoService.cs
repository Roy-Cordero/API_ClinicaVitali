using API_ClinicaVitali.Data;
using API_ClinicaVitali.Modelo;

namespace API_ClinicaVitali.Servicios
{
    public class MedicoService
    {
        private readonly JsonFileService<Medico> _archivo;

        public MedicoService(JsonFileService<Medico> archivo)
        {
            _archivo = archivo;
        }

        public List<Medico> ObtenerTodos()
        {
            return _archivo.Leer();
        }

        public Medico? ObtenerPorId(int id)
        {
            return _archivo.Leer()
                .FirstOrDefault(m => m.Id == id);
        }

        public Medico Crear(Medico medico)
        {
            var medicos = _archivo.Leer();

            medico.Id = medicos.Count == 0
                ? 1
                : medicos.Max(m => m.Id) + 1;

            medicos.Add(medico);
            _archivo.Guardar(medicos);

            return medico;
        }

        public bool Eliminar(int id)
        {
            var medicos = _archivo.Leer();
            var medico = medicos.FirstOrDefault(m => m.Id == id);

            if (medico == null)
                return false;

            medicos.Remove(medico);
            _archivo.Guardar(medicos);

            return true;
        }

        public void GuardarCambios(List<Medico> medicos)
        {
            _archivo.Guardar(medicos);
        }
    }
}
