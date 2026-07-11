namespace Application.Common;

/// <summary>
/// Se violó una regla de negocio (ej. eliminar el último Admin, o la propia cuenta).
/// El endpoint la traduce a 409 Conflict.
/// </summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}
