using Microsoft.EntityFrameworkCore;
using Veterinaria.Data;
using Veterinaria.Exceptions;
using Veterinaria.Models;

namespace Veterinaria.Services;

public class HistorialService
{
    private readonly VetDbContext _context;

    public HistorialService(VetDbContext context)
    {
        _context = context;
    }

    public async Task MostrarHistorialAsync(int mascotaId)
    {
        try
        {
            Mascota? mascota = await _context.Mascotas
                .Include(m => m.Propietario)
                .FirstOrDefaultAsync(m => m.Id == mascotaId);

            if (mascota == null)
                throw new VetException($"No se encontró la mascota con Id {mascotaId}.");

            // LINQ: citas con su tratamiento y medicamentos
            List<Cita> citas = await _context.Citas
                .Where(c => c.MascotaId == mascotaId)
                .Include(c => c.Veterinario)
                .Include(c => c.Tratamiento)
                    .ThenInclude(t => t!.TratamientoMedicamentos)
                        .ThenInclude(tm => tm.Medicamento)
                .OrderBy(c => c.Fecha)
                .ToListAsync();

            Console.WriteLine($"\n📋 HISTORIAL CLÍNICO: {mascota.Nombre} ({mascota.Especie} - {mascota.Raza})");
            Console.WriteLine($"   Propietario: {mascota.Propietario.Nombre}");
            Console.WriteLine(new string('─', 60));

            if (!citas.Any())
            {
                Console.WriteLine("   Sin historial registrado.");
                return;
            }

            foreach (Cita cita in citas)
            {
                Console.WriteLine($"\n  📅 Cita #{cita.Id} — {cita.Fecha:dd/MM/yyyy} {cita.HoraInicio} - {cita.HoraFin}");
                Console.WriteLine($"     Veterinario: {cita.Veterinario.Nombre}");
                Console.WriteLine($"     Estado: {cita.Estado}");

                if (cita.Tratamiento != null)
                {
                    Console.WriteLine($"     🩺 Diagnóstico: {cita.Tratamiento.Diagnostico}");
                    Console.WriteLine($"        Observaciones: {cita.Tratamiento.Observaciones}");

                    foreach (TratamientoMedicamento tm in cita.Tratamiento.TratamientoMedicamentos)
                    {
                        Console.WriteLine($"        💊 {tm.Medicamento.Nombre} — {tm.Dosis} / {tm.Frecuencia}");
                    }
                }
            }

            Console.WriteLine(new string('─', 60));
        }
        catch (VetException) { throw; }
        catch (Exception ex)
        {
            throw new VetException($"Error al consultar historial: {ex.Message}");
        }
    }
}
