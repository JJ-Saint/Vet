namespace Veterinaria.Models;

public class Mascota
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty; // Perro, Gato, etc.
    public string Raza { get; set; } = string.Empty;
    public int Edad { get; set; }
    public double Peso { get; set; }

    // FK
    public int PropietarioId { get; set; }
    public Propietario Propietario { get; set; } = null!;

    // Navegación
    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
}
