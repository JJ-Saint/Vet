namespace Veterinaria.Exceptions;

// Excepción propia para reglas de negocio
public class VetException : Exception
{
    public VetException(string message) : base(message) { }
}
