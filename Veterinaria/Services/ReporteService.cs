using Microsoft.EntityFrameworkCore;
using Veterinaria.Data;
using Veterinaria.Models;

namespace Veterinaria.Services;

public class ReporteService
{
    private readonly VetDbContext _context;

    public ReporteService(VetDbContext context)
    {
        _context = context;
    }

    // ── Veterinario con más citas ────────────────────────────────────────
    public async Task ReporteVeterinarioMasCitasAsync()
    {
        var resultado = await _context.Citas
            .GroupBy(c => c.Veterinario.Nombre)
            .Select(g => new { Veterinario = g.Key, Total = g.Count() })
            .OrderByDescending(x => x.Total)
            .ToListAsync();

        Console.WriteLine("\n📊 VETERINARIOS CON MÁS CITAS:");
        Console.WriteLine(new string('─', 40));
        foreach (var item in resultado)
            Console.WriteLine($"   {item.Veterinario,-25} → {item.Total} citas");
    }

    // ── Mascotas más atendidas ───────────────────────────────────────────
    public async Task ReporteMascotasMasAtendidasAsync()
    {
        var resultado = await _context.Citas
            .Where(c => c.Estado == EstadoCita.Atendida)
            .GroupBy(c => c.Mascota.Nombre)
            .Select(g => new { Mascota = g.Key, Total = g.Count() })
            .OrderByDescending(x => x.Total)
            .Take(10)
            .ToListAsync();

        Console.WriteLine("\n📊 MASCOTAS MÁS ATENDIDAS:");
        Console.WriteLine(new string('─', 40));
        foreach (var item in resultado)
            Console.WriteLine($"   {item.Mascota,-25} → {item.Total} atenciones");
    }

    // ── Medicamentos más utilizados ──────────────────────────────────────
    public async Task ReporteMedicamentosMasUsadosAsync()
    {
        var resultado = await _context.TratamientoMedicamentos
            .GroupBy(tm => tm.Medicamento.Nombre)
            .Select(g => new { Medicamento = g.Key, Total = g.Count() })
            .OrderByDescending(x => x.Total)
            .ToListAsync();

        Console.WriteLine("\n📊 MEDICAMENTOS MÁS UTILIZADOS:");
        Console.WriteLine(new string('─', 40));
        foreach (var item in resultado)
            Console.WriteLine($"   {item.Medicamento,-25} → {item.Total} usos");
    }

    // ── Tasa de inasistencia ─────────────────────────────────────────────
    public async Task ReporteTasaInasistenciaAsync()
    {
        int total = await _context.Citas.CountAsync();
        int noAsistio = await _context.Citas
            .CountAsync(c => c.Estado == EstadoCita.NoAsistio);

        double tasa = total > 0 ? (double)noAsistio / total * 100 : 0;

        Console.WriteLine("\n📊 TASA DE INASISTENCIA:");
        Console.WriteLine(new string('─', 40));
        Console.WriteLine($"   Total citas:      {total}");
        Console.WriteLine($"   No asistieron:    {noAsistio}");
        Console.WriteLine($"   Tasa:             {tasa:F1}%");
    }

    // ── Generar todos los reportes ───────────────────────────────────────
    public async Task GenerarTodosAsync()
    {
        await ReporteVeterinarioMasCitasAsync();
        await ReporteMascotasMasAtendidasAsync();
        await ReporteMedicamentosMasUsadosAsync();
        await ReporteTasaInasistenciaAsync();
    }
}
