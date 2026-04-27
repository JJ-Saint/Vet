namespace Veterinaria.Models;

// Tabla pivote Tratamiento ←→ Medicamento
public class TratamientoMedicamento
{
    public int TratamientoId { get; set; }
    public Tratamiento Tratamiento { get; set; } = null!;

    public int MedicamentoId { get; set; }
    public Medicamento Medicamento { get; set; } = null!;

    public string Dosis { get; set; } = string.Empty;       // Ej: "5mg"
    public string Frecuencia { get; set; } = string.Empty;  // Ej: "cada 8 horas"
}
