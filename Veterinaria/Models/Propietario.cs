namespace Veterinaria.Models;

public class Propietario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty; // único
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;     // único

    // Navegación
    public ICollection<Mascota> Mascotas { get; set; } = new List<Mascota>();
}
