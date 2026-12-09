namespace API_ClinicaVitali.Modelo
{
    public class Paciente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Cedula { get; set; } = string.Empty;
        public DateTime Fecha_Nacimiento { get; set; }
        public string Genero { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Estado_Clinico { get; set; } = string.Empty;
        public DateTime Fecha_Registro { get; set; }
    }
}
