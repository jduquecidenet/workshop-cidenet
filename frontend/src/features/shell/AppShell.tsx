import { useState } from "react";
import { useAuth } from "../auth/AuthContext";
import { AuditLogPage } from "../audit/AuditLogPage";
import { PermissionsPage } from "../permissions/PermissionsPage";
import { ProfilePage } from "../profile/ProfilePage";
import { UsersPage } from "../users/UsersPage";

type View = "users" | "permissions" | "profile" | "audit";

function viewsForRole(role: string): { key: View; label: string }[] {
  const views: { key: View; label: string }[] = [];
  if (role === "Admin" || role === "Editor") {
    views.push({ key: "users", label: "Usuarios" });
    views.push({ key: "permissions", label: "Permisos" });
  }
  views.push({ key: "profile", label: "Mi perfil" });
  if (role === "Admin") {
    views.push({ key: "audit", label: "Reportes" });
  }
  return views;
}

export function AppShell() {
  const { user, logout } = useAuth();
  const role = user?.role ?? "Viewer";
  const views = viewsForRole(role);
  const [view, setView] = useState<View>(views[0]?.key ?? "profile");

  return (
    <div className="app-shell">
      <header className="app-header">
        <h1>Administración de usuarios</h1>
        <nav aria-label="Principal">
          {views.map((v) => (
            <button
              key={v.key}
              type="button"
              aria-current={view === v.key}
              onClick={() => setView(v.key)}
            >
              {v.label}
            </button>
          ))}
        </nav>
        <div className="app-user">
          {user && <span>{user.email}</span>}
          <button type="button" onClick={() => void logout()}>
            Cerrar sesión
          </button>
        </div>
      </header>
      <main>
        {view === "users" && <UsersPage role={role} />}
        {view === "permissions" && <PermissionsPage role={role} />}
        {view === "profile" && user && <ProfilePage user={user} />}
        {view === "audit" && <AuditLogPage />}
      </main>
    </div>
  );
}
