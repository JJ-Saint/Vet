using Microsoft.EntityFrameworkCore;
using Veterinaria.Data;
using Veterinaria.Exceptions;
using Veterinaria.Models;

namespace Veterinaria.Services;

public class MascotaService
{
    private readonly VetDbContext _context;

    public MascotaService(VetDbContext context)
    {
        _context = context;
    }

    public async Task<Mascota> RegistrarAsync(Mascota mascota)
    {
        try
        {
            // Verificar que el propietario existe
            bool existePropietario = await _context.Propietarios
                .AnyAsync(p => p.Id == mascota.PropietarioId);

            if (!existePropietario)
                throw new VetException($"No existe el propietario con Id {mascota.PropietarioId}.");

            _context.Mascotas.Add(mascota);
            await _context.SaveChangesAsync();

            Console.WriteLine($"✅ Mascota '{mascota.Nombre}' registrada correctamente.");
            return mascota;
        }
        catch (VetException) { throw; }
        catch (Exception ex)
        {
            throw new VetException($"Error al registrar mascota: {ex.Message}");
        }
    }

    public async Task<List<Mascota>> ObtenerTodosAsync()
    {
        return await _context.Mascotas
            .Include(m => m.Propietario)
            .OrderBy(m => m.Nombre)
            .ToListAsync();
    }

    public async Task<Mascota> ObtenerPorIdAsync(int id)
    {
        Mascota? mascota = await _context.Mascotas
            .Include(m => m.Propietario)
            .Include(m => m.Citas)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (mascota == null)
            throw new VetException($"No se encontró la mascota con Id {id}.");

        return mascota;
    }

    public async Task ActualizarAsync(Mascota mascota)
    {
        _context.Mascotas.Update(mascota);
        await _context.SaveChangesAsync();
        Console.WriteLine($"✅ Mascota '{mascota.Nombre}' actualizada.");
    }

    public async Task EliminarAsync(int id)
    {
        Mascota mascota = await ObtenerPorIdAsync(id);
        _context.Mascotas.Remove(mascota);
        await _context.SaveChangesAsync();
        Console.WriteLine($"✅ Mascota '{mascota.Nombre}' eliminada.");
    }
}
