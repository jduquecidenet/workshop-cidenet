namespace Application.Common;

/// <summary>
/// Error de validación de negocio asociado a un campo concreto. El endpoint lo traduce a
/// un mensaje específico junto al campo (US-001) — la parte de UI se cubre en el frontend.
/// </summary>
public class ValidationException : Exception
{
    public string Field { get; }

    public ValidationException(string field, string message) : base(message)
    {
        Field = field;
    }
}
