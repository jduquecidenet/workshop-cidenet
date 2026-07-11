import { useAuth } from "../auth/AuthContext";
import { UsersPage } from "../users/UsersPage";

export function AppShell() {
  const { user, logout } = useAuth();
  const canSeeUsers = user?.role === "Admin" || user?.role === "Editor";

  return (
    <div className="app-shell">
      <header className="app-header">
        <h1>Administración de usuarios</h1>
        <div className="app-user">
          {user && <span>{user.email}</span>}
          <button type="button" onClick={() => void logout()}>
            Cerrar sesión
          </button>
        </div>
      </header>
      <main>
        {user && canSeeUsers ? (
          <UsersPage role={user.role} />
        ) : (
          <p>Bienvenido{user ? `, ${user.firstName}` : ""}. (Tu perfil se gestiona en Mi perfil.)</p>
        )}
      </main>
    </div>
  );
}
