using Microsoft.EntityFrameworkCore;
using Veterinaria.Data;
using Veterinaria.Exceptions;
using Veterinaria.Models;

namespace Veterinaria.Services;

public class VeterinarioService
{
    private readonly VetDbContext _context;

    public VeterinarioService(VetDbContext context)
    {
        _context = context;
    }

    public async Task<Veterinario> RegistrarAsync(Veterinario veterinario)
    {
        try
        {
            // No duplicar por nombre + especialidad
            bool existe = await _context.Veterinarios
                .AnyAsync(v => v.Nombre == veterinario.Nombre
                            && v.Especialidad == veterinario.Especialidad);

            if (existe)
                throw new VetException($"Ya existe '{veterinario.Nombre}' con especialidad '{veterinario.Especialidad}'.");

            _context.Veterinarios.Add(veterinario);
            await _context.SaveChangesAsync();

            Console.WriteLine($"✅ Veterinario '{veterinario.Nombre}' registrado.");
            return veterinario;
        }
        catch (VetException) { throw; }
        catch (Exception ex)
        {
            throw new VetException($"Error al registrar veterinario: {ex.Message}");
        }
    }

    public async Task<List<Veterinario>> ObtenerTodosAsync()
    {
        return await _context.Veterinarios
            .OrderBy(v => v.Nombre)
            .ToListAsync();
    }

    public async Task<Veterinario> ObtenerPorIdAsync(int id)
    {
        Veterinario? veterinario = await _context.Veterinarios
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veterinario == null)
            throw new VetException($"No se encontró el veterinario con Id {id}.");

        return veterinario;
    }

    // Verifica si el veterinario está dentro de su horario para una hora dada
    public bool EstaDisponibleEnHorario(Veterinario vet, TimeSpan horaInicio, TimeSpan horaFin)
    {
        TimeSpan inicio = TimeSpan.Parse(vet.HorarioInicio);
        TimeSpan fin    = TimeSpan.Parse(vet.HorarioFin);

        return horaInicio >= inicio && horaFin <= fin;
    }
}
