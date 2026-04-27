using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Veterinaria.Data;
using Veterinaria.Exceptions;
using Veterinaria.Models;
using Veterinaria.Services;

// ─── CONFIGURACIÓN DE SERVICIOS ──────────────────────────────────────────────
ServiceCollection services = new ServiceCollection();

// MySQL con Pomelo
string connectionString = "Server=localhost;Database=veterinaria_db;User=root;Password=TuPassword;";

services.AddDbContext<VetDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
);

// Registrar servicios
services.AddScoped<NotificacionService>();
services.AddScoped<VeterinarioService>();
services.AddScoped<PropietarioService>();
services.AddScoped<MascotaService>();
services.AddScoped<CitaService>();
services.AddScoped<TratamientoService>();
services.AddScoped<HistorialService>();
services.AddScoped<ReporteService>();

ServiceProvider sp = services.BuildServiceProvider();

// ─── MIGRACIONES AUTOMÁTICAS AL INICIAR ──────────────────────────────────────
using (IServiceScope scope = sp.CreateScope())
{
    VetDbContext db = scope.ServiceProvider.GetRequiredService<VetDbContext>();
    await db.Database.MigrateAsync();
    Console.WriteLine("✅ Base de datos lista.\n");
}

// ─── DEMO DE USO ─────────────────────────────────────────────────────────────
using (IServiceScope scope = sp.CreateScope())
{
    PropietarioService propService  = scope.ServiceProvider.GetRequiredService<PropietarioService>();
    MascotaService     mascService  = scope.ServiceProvider.GetRequiredService<MascotaService>();
    VeterinarioService vetService   = scope.ServiceProvider.GetRequiredService<VeterinarioService>();
    CitaService        citaService  = scope.ServiceProvider.GetRequiredService<CitaService>();
    TratamientoService tratService  = scope.ServiceProvider.GetRequiredService<TratamientoService>();
    HistorialService   histService  = scope.ServiceProvider.GetRequiredService<HistorialService>();
    ReporteService     repService   = scope.ServiceProvider.GetRequiredService<ReporteService>();

    try
    {
        // 1. Registrar propietario
        Propietario propietario = await propService.RegistrarAsync(new Propietario
        {
            Nombre    = "Andrés Cortés",
            Documento = "1000123456",
            Telefono  = "3001234567",
            Email     = "andres@email.com"
        });

        // 2. Registrar mascota
        Mascota mascota = await mascService.RegistrarAsync(new Mascota
        {
            Nombre        = "Firulais",
            Especie       = "Perro",
            Raza          = "Labrador",
            Edad          = 3,
            Peso          = 25.5,
            PropietarioId = propietario.Id
        });

        // 3. Registrar veterinario
        Veterinario vet = await vetService.RegistrarAsync(new Veterinario
        {
            Nombre        = "Dra. López",
            Especialidad  = "Cirugía",
            HorarioInicio = "08:00",
            HorarioFin    = "16:00"
        });

        // 4. Registrar medicamento
        Medicamento med = await tratService.RegistrarMedicamentoAsync(new Medicamento
        {
            Nombre     = "Amoxicilina",
            Disponible = true
        });

        // 5. Agendar cita
        Cita cita = await citaService.RegistrarAsync(new Cita
        {
            MascotaId     = mascota.Id,
            VeterinarioId = vet.Id,
            Fecha         = DateTime.Today.AddDays(1),
            HoraInicio    = new TimeSpan(9, 0, 0),
            HoraFin       = new TimeSpan(10, 0, 0)
        });

        // 6. Marcar como atendida
        await citaService.CambiarEstadoAsync(cita.Id, EstadoCita.Atendida);

        // 7. Registrar tratamiento
        await tratService.RegistrarAsync(
            citaId: cita.Id,
            diagnostico: "Infección leve",
            observaciones: "Reposo 3 días",
            medicamentos: new List<(int, string, string)>
            {
                (med.Id, "250mg", "Cada 12 horas")
            }
        );

        // 8. Ver historial
        await histService.MostrarHistorialAsync(mascota.Id);

        // 9. Reportes
        await repService.GenerarTodosAsync();
    }
    catch (VetException ex)
    {
        Console.WriteLine($"\n❌ ERROR: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n❌ ERROR INESPERADO: {ex.Message}");
    }
}
