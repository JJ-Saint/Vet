namespace Veterinaria.Models;

public class Veterinario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;

    // Horario: "08:00-17:00"
    public string HorarioInicio { get; set; } = "08:00";
    public string HorarioFin { get; set; } = "17:00";

    // Navegación
    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
}
