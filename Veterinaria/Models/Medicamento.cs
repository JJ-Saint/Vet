namespace Veterinaria.Models;

public class Medicamento
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Disponible { get; set; } = true; // disponibilidad simulada

    // Navegación
    public ICollection<TratamientoMedicamento> TratamientoMedicamentos { get; set; }
        = new List<TratamientoMedicamento>();
}
