import "./App.css";
import { AuthProvider, useAuth } from "./features/auth/AuthContext";
import { ChangePasswordPage } from "./features/auth/ChangePasswordPage";
import { LoginPage } from "./features/auth/LoginPage";
import { AppShell } from "./features/shell/AppShell";

function AuthenticatedApp() {
  const { status } = useAuth();

  switch (status) {
    case "loading":
      return <p>Cargando…</p>;
    case "anonymous":
      return <LoginPage />;
    case "mustChange":
      return <ChangePasswordPage />;
    case "authenticated":
      return <AppShell />;
  }
}

export default function App() {
  return (
    <AuthProvider>
      <AuthenticatedApp />
    </AuthProvider>
  );
}
