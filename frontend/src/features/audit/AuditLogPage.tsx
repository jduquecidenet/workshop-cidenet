import { useEffect, useState } from "react";
import { getAuditLog, type AuditEntry } from "../../api/client";

export function AuditLogPage() {
  const [entries, setEntries] = useState<AuditEntry[]>([]);
  const [loaded, setLoaded] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    getAuditLog()
      .then(setEntries)
      .catch(() => setError("No se pudo cargar el log de auditoría."))
      .finally(() => setLoaded(true));
  }, []);

  return (
    <section>
      <h2>Reporte de auditoría</h2>
      {error && <p role="alert" className="error">{error}</p>}
      {loaded && entries.length === 0 && !error ? (
        <p>Sin entradas de auditoría.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th>Fecha</th>
              <th>Acción</th>
              <th>Actor</th>
              <th>Usuario afectado</th>
              <th>Detalle</th>
            </tr>
          </thead>
          <tbody>
            {entries.map((e) => (
              <tr key={e.id}>
                <td>{new Date(e.timestamp).toLocaleString()}</td>
                <td>{e.action}</td>
                <td>{e.actorUserId ?? "—"}</td>
                <td>{e.targetUserId ?? "—"}</td>
                <td>{e.details ?? "—"}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  );
}
