using Microsoft.EntityFrameworkCore;
using Veterinaria.Data;
using Veterinaria.Exceptions;
using Veterinaria.Models;

namespace Veterinaria.Services;

public class TratamientoService
{
    private readonly VetDbContext _context;
    private readonly NotificacionService _notifService;

    public TratamientoService(VetDbContext context, NotificacionService notifService)
    {
        _context = context;
        _notifService = notifService;
    }

    // ── Registrar tratamiento ────────────────────────────────────────────
    public async Task<Tratamiento> RegistrarAsync(int citaId, string diagnostico,
                                                   string observaciones,
                                                   List<(int MedicamentoId, string Dosis, string Frecuencia)> medicamentos)
    {
        try
        {
            // Solo en citas Atendidas
            Cita? cita = await _context.Citas
                .Include(c => c.Tratamiento)
                .FirstOrDefaultAsync(c => c.Id == citaId);

            if (cita == null)
                throw new VetException($"No se encontró la cita {citaId}.");

            if (cita.Estado != EstadoCita.Atendida)
                throw new VetException("Solo se pueden registrar tratamientos en citas con estado 'Atendida'.");

            if (cita.Tratamiento != null)
                throw new VetException("Esta cita ya tiene un tratamiento registrado.");

            // Crear tratamiento
            Tratamiento tratamiento = new()
            {
                CitaId = citaId,
                Diagnostico = diagnostico,
                Observaciones = observaciones
            };

            _context.Tratamientos.Add(tratamiento);
            await _context.SaveChangesAsync();

            // Asociar medicamentos validando disponibilidad
            foreach (var (medId, dosis, frecuencia) in medicamentos)
            {
                Medicamento? med = await _context.Medicamentos
                    .FirstOrDefaultAsync(m => m.Id == medId);

                if (med == null)
                    throw new VetException($"No se encontró el medicamento con Id {medId}.");

                if (!med.Disponible)
                    throw new VetException($"El medicamento '{med.Nombre}' no está disponible.");

                _context.TratamientoMedicamentos.Add(new TratamientoMedicamento
                {
                    TratamientoId = tratamiento.Id,
                    MedicamentoId = medId,
                    Dosis = dosis,
                    Frecuencia = frecuencia
                });
            }

            await _context.SaveChangesAsync();

            // Notificación
            await _notifService.EnviarTratamientoAsignadoAsync(tratamiento);

            Console.WriteLine($"✅ Tratamiento registrado para cita #{citaId}.");
            return tratamiento;
        }
        catch (VetException) { throw; }
        catch (Exception ex)
        {
            throw new VetException($"Error al registrar tratamiento: {ex.Message}");
        }
    }

    // ── Medicamentos CRUD básico ─────────────────────────────────────────
    public async Task<Medicamento> RegistrarMedicamentoAsync(Medicamento med)
    {
        _context.Medicamentos.Add(med);
        await _context.SaveChangesAsync();
        Console.WriteLine($"✅ Medicamento '{med.Nombre}' registrado.");
        return med;
    }

    public async Task<List<Medicamento>> ObtenerMedicamentosAsync()
    {
        return await _context.Medicamentos.OrderBy(m => m.Nombre).ToListAsync();
    }
}
