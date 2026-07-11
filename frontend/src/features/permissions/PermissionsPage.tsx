import { useCallback, useEffect, useState } from "react";
import { getPermissions, updatePermission, type PermissionRow } from "../../api/client";

interface Props {
  role: string;
}

const ACTIONS: { key: keyof PermissionRow; label: string }[] = [
  { key: "canCreate", label: "Create" },
  { key: "canRead", label: "Read" },
  { key: "canUpdate", label: "Update" },
  { key: "canDelete", label: "Delete" },
];

export function PermissionsPage({ role }: Props) {
  const canEdit = role === "Admin";
  const [rows, setRows] = useState<PermissionRow[]>([]);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async () => {
    setError(null);
    try {
      setRows(await getPermissions());
    } catch {
      setError("No se pudo cargar la matriz de permisos.");
    }
  }, []);

  useEffect(() => {
    void load();
  }, [load]);

  async function toggle(rowItem: PermissionRow, actionKey: keyof PermissionRow, actionLabel: string) {
    // La columna Admin no es editable (US-006).
    if (!canEdit || rowItem.role === "Admin") return;
    try {
      await updatePermission(rowItem.role, rowItem.resource, actionLabel, !rowItem[actionKey]);
      await load();
    } catch {
      setError("No se pudo actualizar el permiso.");
    }
  }

  return (
    <section>
      <h2>Matriz de permisos</h2>
      {error && <p role="alert" className="error">{error}</p>}
      <table>
        <thead>
          <tr>
            <th>Rol</th>
            <th>Recurso</th>
            {ACTIONS.map((a) => (
              <th key={a.label}>{a.label}</th>
            ))}
          </tr>
        </thead>
        <tbody>
          {rows.map((r) => (
            <tr key={`${r.role}-${r.resource}`}>
              <td>{r.role}</td>
              <td>{r.resource}</td>
              {ACTIONS.map((a) => (
                <td key={a.label}>
                  <input
                    type="checkbox"
                    data-testid={`perm-${r.role}-${r.resource}-${a.label}`}
                    aria-label={`${r.role} ${r.resource} ${a.label}`}
                    checked={Boolean(r[a.key])}
                    disabled={!canEdit || r.role === "Admin"}
                    onChange={() => void toggle(r, a.key, a.label)}
                  />
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </section>
  );
}
