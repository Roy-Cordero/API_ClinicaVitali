using System.Text.Json;

namespace API_ClinicaVitali.Data
{
    public class JsonFileService<T>
    {
        private readonly string _rutaArchivo;

        private readonly JsonSerializerOptions _opciones = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public JsonFileService(
            Microsoft.AspNetCore.Hosting.IWebHostEnvironment environment,
            string nombreArchivo)
        {
            string carpeta = Path.Combine(
                environment.ContentRootPath, "Archivos");

            Directory.CreateDirectory(carpeta);

            _rutaArchivo = Path.Combine(carpeta, nombreArchivo);

            if (!File.Exists(_rutaArchivo))
            {
                File.WriteAllText(_rutaArchivo, "[]");
            }
        }

        public List<T> Leer()
        {
            string contenido = File.ReadAllText(_rutaArchivo);

            return JsonSerializer.Deserialize<List<T>>(
                contenido, _opciones) ?? new List<T>();
        }

        public void Guardar(List<T> datos)
        {
            string contenido = JsonSerializer.Serialize(
                datos, _opciones);

            File.WriteAllText(_rutaArchivo, contenido);
        }
    }
}
