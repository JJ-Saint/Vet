namespace Veterinaria.Models;

public class Tratamiento
{
    public int Id { get; set; }
    public string Diagnostico { get; set; } = string.Empty;
    public string Observaciones { get; set; } = string.Empty;

    // FK (1-1 con Cita)
    public int CitaId { get; set; }
    public Cita Cita { get; set; } = null!;

    // Navegación muchos a muchos con Medicamento
    public ICollection<TratamientoMedicamento> TratamientoMedicamentos { get; set; }
        = new List<TratamientoMedicamento>();
}
