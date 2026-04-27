namespace Veterinaria.Models;

public enum EstadoCita
{
    Programada,
    Cancelada,
    Atendida,
    NoAsistio
}

public class Cita
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public EstadoCita Estado { get; set; } = EstadoCita.Programada;

    // FKs
    public int MascotaId { get; set; }
    public Mascota Mascota { get; set; } = null!;

    public int VeterinarioId { get; set; }
    public Veterinario Veterinario { get; set; } = null!;

    // Navegación
    public Tratamiento? Tratamiento { get; set; }
}
