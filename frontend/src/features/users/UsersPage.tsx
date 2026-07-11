import { useCallback, useEffect, useState, type FormEvent } from "react";
import { listUsers, type PagedResult, type User } from "../../api/client";
import { DeleteUserModal } from "./DeleteUserModal";
import { UserFormModal } from "./UserFormModal";

interface Props {
  role: string;
}

type ModalState =
  | { kind: "none" }
  | { kind: "create" }
  | { kind: "edit"; user: User }
  | { kind: "delete"; user: User };

export function UsersPage({ role }: Props) {
  const canManage = role === "Admin";

  const [result, setResult] = useState<PagedResult<User> | null>(null);
  const [searchInput, setSearchInput] = useState("");
  const [search, setSearch] = useState("");
  const [roleFilter, setRoleFilter] = useState("");
  const [statusFilter, setStatusFilter] = useState("");
  const [page, setPage] = useState(1);
  const [modal, setModal] = useState<ModalState>({ kind: "none" });
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async () => {
    setError(null);
    try {
      const data = await listUsers({
        search: search || undefined,
        role: roleFilter || undefined,
        status: statusFilter || undefined,
        page,
      });
      setResult(data);
    } catch {
      setError("No se pudieron cargar los usuarios.");
    }
  }, [search, roleFilter, statusFilter, page]);

  useEffect(() => {
    void load();
  }, [load]);

  function submitSearch(event: FormEvent) {
    event.preventDefault();
    setPage(1);
    setSearch(searchInput);
  }

  function closeAndReload() {
    setModal({ kind: "none" });
    void load();
  }

  const items = result?.items ?? [];
  const totalPages = result ? Math.max(1, Math.ceil(result.total / result.pageSize)) : 1;

  return (
    <section>
      <div className="users-toolbar">
        <h2>Usuarios</h2>
        {canManage && (
          <button type="button" onClick={() => setModal({ kind: "create" })}>
            Nuevo usuario
          </button>
        )}
      </div>

      <form onSubmit={submitSearch} className="users-filters">
        <label htmlFor="search">Buscar</label>
        <input
          id="search"
          value={searchInput}
          onChange={(e) => setSearchInput(e.target.value)}
          placeholder="Nombre o email"
        />

        <label htmlFor="roleFilter">Rol</label>
        <select
          id="roleFilter"
          value={roleFilter}
          onChange={(e) => {
            setPage(1);
            setRoleFilter(e.target.value);
          }}
        >
          <option value="">Todos</option>
          <option value="Admin">Admin</option>
          <option value="Editor">Editor</option>
          <option value="Viewer">Viewer</option>
        </select>

        <label htmlFor="statusFilter">Estado</label>
        <select
          id="statusFilter"
          value={statusFilter}
          onChange={(e) => {
            setPage(1);
            setStatusFilter(e.target.value);
          }}
        >
          <option value="">Todos</option>
          <option value="Active">Activo</option>
          <option value="Inactive">Inactivo</option>
        </select>

        <button type="submit">Buscar</button>
      </form>

      {error && <p role="alert" className="error">{error}</p>}

      <table>
        <thead>
          <tr>
            <th>Nombre</th>
            <th>Email</th>
            <th>Rol</th>
            <th>Estado</th>
            {canManage && <th>Acciones</th>}
          </tr>
        </thead>
        <tbody>
          {items.length === 0 ? (
            <tr>
              <td colSpan={canManage ? 5 : 4}>No se encontraron usuarios.</td>
            </tr>
          ) : (
            items.map((u) => (
              <tr key={u.id}>
                <td>{u.firstName} {u.lastName}</td>
                <td>{u.email}</td>
                <td>{u.role}</td>
                <td>{u.status}</td>
                {canManage && (
                  <td>
                    <button type="button" onClick={() => setModal({ kind: "edit", user: u })}>
                      Editar
                    </button>
                    <button type="button" onClick={() => setModal({ kind: "delete", user: u })}>
                      Eliminar
                    </button>
                  </td>
                )}
              </tr>
            ))
          )}
        </tbody>
      </table>

      <div className="pagination">
        <button type="button" disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>
          Anterior
        </button>
        <span>Página {page} de {totalPages}</span>
        <button type="button" disabled={page >= totalPages} onClick={() => setPage((p) => p + 1)}>
          Siguiente
        </button>
      </div>

      {modal.kind === "create" && (
        <UserFormModal mode="create" onClose={() => setModal({ kind: "none" })} onSaved={closeAndReload} />
      )}
      {modal.kind === "edit" && (
        <UserFormModal mode="edit" existing={modal.user} onClose={() => setModal({ kind: "none" })} onSaved={closeAndReload} />
      )}
      {modal.kind === "delete" && (
        <DeleteUserModal target={modal.user} onClose={() => setModal({ kind: "none" })} onDeleted={closeAndReload} />
      )}
    </section>
  );
}
