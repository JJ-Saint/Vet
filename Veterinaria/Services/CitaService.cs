using Microsoft.EntityFrameworkCore;
using Veterinaria.Data;
using Veterinaria.Exceptions;
using Veterinaria.Models;

namespace Veterinaria.Services;

public class CitaService
{
    private readonly VetDbContext _context;
    private readonly VeterinarioService _vetService;
    private readonly NotificacionService _notifService;

    // Diccionario en memoria: MascotaId → fecha de bloqueo (regla de 3 inasistencias)
    private static readonly Dictionary<int, DateTime> _bloqueosMascota = new();

    public CitaService(VetDbContext context,
                       VeterinarioService vetService,
                       NotificacionService notifService)
    {
        _context = context;
        _vetService = vetService;
        _notifService = notifService;
    }

    // ── Registrar cita ───────────────────────────────────────────────────
    public async Task<Cita> RegistrarAsync(Cita cita)
    {
        try
        {
            // 1. No fechas pasadas
            if (cita.Fecha.Date < DateTime.Today)
                throw new VetException("No se pueden agendar citas en fechas pasadas.");

            // 2. Hora fin > hora inicio
            if (cita.HoraFin <= cita.HoraInicio)
                throw new VetException("La hora de fin debe ser mayor a la hora de inicio.");

            // 3. Verificar bloqueo por inasistencias
            if (_bloqueosMascota.TryGetValue(cita.MascotaId, out DateTime fechaBloqueo))
            {
                if (DateTime.Now < fechaBloqueo)
                    throw new VetException($"La mascota está bloqueada hasta {fechaBloqueo:dd/MM/yyyy} por 3 inasistencias.");

                _bloqueosMascota.Remove(cita.MascotaId); // expiró el bloqueo
            }

            // 4. Máximo 2 citas activas por mascota
            int citasActivas = await _context.Citas
                .CountAsync(c => c.MascotaId == cita.MascotaId
                              && c.Estado == EstadoCita.Programada);

            if (citasActivas >= 2)
                throw new VetException("La mascota ya tiene 2 citas activas. No se pueden agendar más.");

            // 5. Obtener veterinario y verificar horario
            Veterinario vet = await _vetService.ObtenerPorIdAsync(cita.VeterinarioId);

            if (!_vetService.EstaDisponibleEnHorario(vet, cita.HoraInicio, cita.HoraFin))
                throw new VetException($"El veterinario '{vet.Nombre}' no atiende en ese horario ({vet.HorarioInicio} - {vet.HorarioFin}).");

            // 6. Sin solapamiento por veterinario
            bool solapaVet = await _context.Citas
                .AnyAsync(c => c.VeterinarioId == cita.VeterinarioId
                            && c.Fecha.Date == cita.Fecha.Date
                            && c.Estado == EstadoCita.Programada
                            && c.HoraInicio < cita.HoraFin
                            && cita.HoraInicio < c.HoraFin);

            if (solapaVet)
                throw new VetException("El veterinario ya tiene una cita en ese horario.");

            // 7. Sin solapamiento por mascota
            bool solapaMascota = await _context.Citas
                .AnyAsync(c => c.MascotaId == cita.MascotaId
                            && c.Fecha.Date == cita.Fecha.Date
                            && c.Estado == EstadoCita.Programada
                            && c.HoraInicio < cita.HoraFin
                            && cita.HoraInicio < c.HoraFin);

            if (solapaMascota)
                throw new VetException("La mascota ya tiene una cita en ese horario.");

            _context.Citas.Add(cita);
            await _context.SaveChangesAsync();

            // Notificación
            await _notifService.EnviarCitaCreadaAsync(cita);

            Console.WriteLine($"✅ Cita registrada para el {cita.Fecha:dd/MM/yyyy} a las {cita.HoraInicio}.");
            return cita;
        }
        catch (VetException) { throw; }
        catch (Exception ex)
        {
            throw new VetException($"Error al registrar cita: {ex.Message}");
        }
    }

    // ── Cambiar estado ───────────────────────────────────────────────────
    public async Task CambiarEstadoAsync(int citaId, EstadoCita nuevoEstado)
    {
        try
        {
            Cita cita = await ObtenerPorIdAsync(citaId);
            EstadoCita estadoAnterior = cita.Estado;
            cita.Estado = nuevoEstado;

            // Si la mascota no asistió, verificar si acumula 3 inasistencias
            if (nuevoEstado == EstadoCita.NoAsistio)
            {
                int inasistencias = await _context.Citas
                    .CountAsync(c => c.MascotaId == cita.MascotaId
                                  && c.Estado == EstadoCita.NoAsistio);

                if (inasistencias + 1 >= 3) // +1 porque aún no se guardó
                {
                    _bloqueosMascota[cita.MascotaId] = DateTime.Now.AddDays(7);
                    Console.WriteLine($"⚠️ Mascota bloqueada 7 días por 3 inasistencias.");
                }
            }

            _context.Citas.Update(cita);
            await _context.SaveChangesAsync();

            // Notificación si se cancela
            if (nuevoEstado == EstadoCita.Cancelada)
                await _notifService.EnviarCitaCanceladaAsync(cita);

            Console.WriteLine($"✅ Cita #{citaId} actualizada a estado: {nuevoEstado}.");
        }
        catch (VetException) { throw; }
        catch (Exception ex)
        {
            throw new VetException($"Error al cambiar estado: {ex.Message}");
        }
    }

    // ── Obtener todos ────────────────────────────────────────────────────
    public async Task<List<Cita>> ObtenerTodosAsync()
    {
        return await _context.Citas
            .Include(c => c.Mascota)
            .Include(c => c.Veterinario)
            .OrderBy(c => c.Fecha).ThenBy(c => c.HoraInicio)
            .ToListAsync();
    }

    public async Task<Cita> ObtenerPorIdAsync(int id)
    {
        Cita? cita = await _context.Citas
            .Include(c => c.Mascota)
            .Include(c => c.Veterinario)
            .Include(c => c.Tratamiento)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cita == null)
            throw new VetException($"No se encontró la cita con Id {id}.");

        return cita;
    }
}
