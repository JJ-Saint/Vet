using Microsoft.EntityFrameworkCore;
using Veterinaria.Data;
using Veterinaria.Exceptions;
using Veterinaria.Models;

namespace Veterinaria.Services;

public class PropietarioService
{
    private readonly VetDbContext _context;

    public PropietarioService(VetDbContext context)
    {
        _context = context;
    }

    // ── Registrar ────────────────────────────────────────────────────────
    public async Task<Propietario> RegistrarAsync(Propietario propietario)
    {
        try
        {
            // Validar duplicados
            bool existeDocumento = await _context.Propietarios
                .AnyAsync(p => p.Documento == propietario.Documento);

            if (existeDocumento)
                throw new VetException($"Ya existe un propietario con el documento {propietario.Documento}.");

            bool existeEmail = await _context.Propietarios
                .AnyAsync(p => p.Email == propietario.Email);

            if (existeEmail)
                throw new VetException($"Ya existe un propietario con el email {propietario.Email}.");

            _context.Propietarios.Add(propietario);
            await _context.SaveChangesAsync();

            Console.WriteLine($"✅ Propietario '{propietario.Nombre}' registrado correctamente.");
            return propietario;
        }
        catch (VetException) { throw; }
        catch (Exception ex)
        {
            throw new VetException($"Error al registrar propietario: {ex.Message}");
        }
    }

    // ── Obtener todos ────────────────────────────────────────────────────
    public async Task<List<Propietario>> ObtenerTodosAsync()
    {
        return await _context.Propietarios
            .Include(p => p.Mascotas)
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }

    // ── Obtener por Id ───────────────────────────────────────────────────
    public async Task<Propietario> ObtenerPorIdAsync(int id)
    {
        Propietario? propietario = await _context.Propietarios
            .Include(p => p.Mascotas)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (propietario == null)
            throw new VetException($"No se encontró el propietario con Id {id}.");

        return propietario;
    }

    // ── Actualizar ───────────────────────────────────────────────────────
    public async Task ActualizarAsync(Propietario propietario)
    {
        try
        {
            _context.Propietarios.Update(propietario);
            await _context.SaveChangesAsync();
            Console.WriteLine($"✅ Propietario '{propietario.Nombre}' actualizado.");
        }
        catch (Exception ex)
        {
            throw new VetException($"Error al actualizar propietario: {ex.Message}");
        }
    }

    // ── Eliminar ─────────────────────────────────────────────────────────
    public async Task EliminarAsync(int id)
    {
        Propietario propietario = await ObtenerPorIdAsync(id);
        _context.Propietarios.Remove(propietario);
        await _context.SaveChangesAsync();
        Console.WriteLine($"✅ Propietario '{propietario.Nombre}' eliminado.");
    }
}
