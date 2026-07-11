namespace Application.Abstractions;

public interface IMaintenanceRepository
{
    /// <summary>Elimina las entradas de auditoría anteriores al corte y devuelve cuántas se purgaron.</summary>
    Task<int> PurgeAuditEntriesOlderThanAsync(DateTime cutoff);
}
