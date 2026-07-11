import { useAuth } from "../auth/AuthContext";

/// Ítems de navegación visibles según el rol. Las pantallas se construyen en las
/// iteraciones 12-13; aquí queda el shell con la navegación y el cierre de sesión.
function navItemsForRole(role: string): string[] {
  switch (role) {
    case "Admin":
      return ["Usuarios", "Permisos", "Reportes"];
    case "Editor":
      return ["Usuarios", "Mi perfil"];
    default:
      return ["Mi perfil"];
  }
}

export function AppShell() {
  const { user, logout } = useAuth();

  return (
    <div className="app-shell">
      <header className="app-header">
        <h1>Administración de usuarios</h1>
        <nav aria-label="Principal">
          {user && navItemsForRole(user.role).map((item) => <span key={item}>{item}</span>)}
        </nav>
        <div className="app-user">
          {user && <span>{user.email}</span>}
          <button type="button" onClick={() => void logout()}>
            Cerrar sesión
          </button>
        </div>
      </header>
      <main>
        <p>Bienvenido{user ? `, ${user.firstName}` : ""}.</p>
      </main>
    </div>
  );
}
