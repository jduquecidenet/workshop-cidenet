import { useState, type FormEvent } from "react";
import { ApiError, changePassword } from "../../api/client";
import { useAuth } from "./AuthContext";

export function ChangePasswordPage() {
  const { completePasswordChange } = useAuth();
  const [current, setCurrent] = useState("");
  const [next, setNext] = useState("");
  const [confirmation, setConfirmation] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    setError(null);
    setSubmitting(true);
    try {
      await changePassword(current, next, confirmation);
      await completePasswordChange();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo cambiar la contraseña.");
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <main className="auth-card">
      <h1>Cambia tu contraseña</h1>
      <p>Debes definir una nueva contraseña antes de continuar.</p>
      <form onSubmit={handleSubmit} noValidate>
        <label htmlFor="current-password">Contraseña actual</label>
        <input
          id="current-password"
          type="password"
          value={current}
          onChange={(e) => setCurrent(e.target.value)}
        />

        <label htmlFor="new-password">Nueva contraseña</label>
        <input
          id="new-password"
          type="password"
          value={next}
          onChange={(e) => setNext(e.target.value)}
        />

        <label htmlFor="confirm-password">Confirmar contraseña</label>
        <input
          id="confirm-password"
          type="password"
          value={confirmation}
          onChange={(e) => setConfirmation(e.target.value)}
        />

        {error && (
          <p role="alert" className="error">
            {error}
          </p>
        )}

        <button type="submit" disabled={submitting}>
          {submitting ? "Guardando…" : "Cambiar contraseña"}
        </button>
      </form>
    </main>
  );
}
