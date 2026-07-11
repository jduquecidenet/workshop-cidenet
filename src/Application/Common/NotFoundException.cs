namespace Application.Common;

/// <summary>El recurso solicitado no existe. El endpoint la traduce a 404.</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}
