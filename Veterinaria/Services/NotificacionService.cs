using Veterinaria.Models;

namespace Veterinaria.Services;

// Servicio simulado de notificaciones por correo
// Para conectar con un SMTP real, reemplaza el Console.WriteLine
// por SmtpClient o un servicio como SendGrid
public class NotificacionService
{
    public Task EnviarCitaCreadaAsync(Cita cita)
    {
        Console.WriteLine($"\n📧 [NOTIFICACIÓN] Cita creada:");
        Console.WriteLine($"   Mascota ID: {cita.MascotaId} | Veterinario ID: {cita.VeterinarioId}");
        Console.WriteLine($"   Fecha: {cita.Fecha:dd/MM/yyyy} {cita.HoraInicio} - {cita.HoraFin}");
        return Task.CompletedTask;
    }

    public Task EnviarCitaCanceladaAsync(Cita cita)
    {
        Console.WriteLine($"\n📧 [NOTIFICACIÓN] Cita #{cita.Id} cancelada.");
        return Task.CompletedTask;
    }

    public Task EnviarTratamientoAsignadoAsync(Tratamiento tratamiento)
    {
        Console.WriteLine($"\n📧 [NOTIFICACIÓN] Tratamiento asignado en cita #{tratamiento.CitaId}.");
        Console.WriteLine($"   Diagnóstico: {tratamiento.Diagnostico}");
        return Task.CompletedTask;
    }
}
