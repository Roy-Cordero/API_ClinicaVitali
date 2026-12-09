using API_ClinicaVitali.Data;
using API_ClinicaVitali.Modelo;
using API_ClinicaVitali.Servicios;

var builder = WebApplication.CreateBuilder(args);

// Configurar controladores
builder.Services.AddControllers();
builder.Services.AddScoped<PacienteService>();
builder.Services.AddScoped<MedicoService>();
builder.Services.AddScoped<CitaService>();

builder.Services.AddAuthentication("BasicAuthentication")
    .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions,
        API_ClinicaVitali.Autenticacion.BasicAuthenticationHandler>(
        "BasicAuthentication", null);

builder.Services.AddAuthorization();

// Configurar documentación OpenAPI
builder.Services.AddOpenApi();

// Registrar almacenamiento JSON de pacientes
builder.Services.AddSingleton(sp =>
    new JsonFileService<Paciente>(
        sp.GetRequiredService<IWebHostEnvironment>(),
        "pacientes.json"));

// Registrar almacenamiento JSON de médicos
builder.Services.AddSingleton(sp =>
    new JsonFileService<Medico>(
        sp.GetRequiredService<IWebHostEnvironment>(),
        "medicos.json"));

// Registrar almacenamiento JSON de citas
builder.Services.AddSingleton(sp =>
    new JsonFileService<CitaMedica>(
        sp.GetRequiredService<IWebHostEnvironment>(),
        "citas.json"));

var app = builder.Build();

// Configurar aplicación
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
