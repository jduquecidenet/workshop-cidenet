import { useEffect, useState, type FormEvent } from "react";
import {
  ApiError,
  createUser,
  listRoles,
  updateUser,
  type User,
} from "../../api/client";
import { passwordStrength } from "./passwordStrength";

interface Props {
  mode: "create" | "edit";
  existing?: User;
  onClose: () => void;
  onSaved: () => void;
}

export function UserFormModal({ mode, existing, onClose, onSaved }: Props) {
  const [firstName, setFirstName] = useState(existing?.firstName ?? "");
  const [secondName, setSecondName] = useState(existing?.secondName ?? "");
  const [lastName, setLastName] = useState(existing?.lastName ?? "");
  const [email, setEmail] = useState(existing?.email ?? "");
  const [password, setPassword] = useState("");
  const [confirmation, setConfirmation] = useState("");
  const [role, setRole] = useState(existing?.role ?? "");
  const [roles, setRoles] = useState<string[]>([]);
  const [showPassword, setShowPassword] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    if (mode === "create") {
      listRoles().then(setRoles).catch(() => setRoles([]));
    }
  }, [mode]);

  const strength = passwordStrength(password);

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    setError(null);
    setSubmitting(true);
    try {
      if (mode === "create") {
        await createUser({
          firstName,
          secondName: secondName || null,
          lastName,
          email,
          password,
          passwordConfirmation: confirmation,
          role,
        });
      } else if (existing) {
        await updateUser(existing.id, {
          firstName,
          secondName: secondName || null,
          lastName,
          email,
        });
      }
      onSaved();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo guardar el usuario.");
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div role="dialog" aria-modal="true" aria-label={mode === "create" ? "Nuevo usuario" : "Editar usuario"} className="modal">
      <div className="modal-card">
        <h2>{mode === "create" ? "Nuevo usuario" : "Editar usuario"}</h2>
        <form onSubmit={handleSubmit} noValidate>
          <label htmlFor="firstName">Nombre</label>
          <input id="firstName" value={firstName} onChange={(e) => setFirstName(e.target.value)} />

          <label htmlFor="secondName">Segundo nombre (opcional)</label>
          <input id="secondName" value={secondName} onChange={(e) => setSecondName(e.target.value)} />

          <label htmlFor="lastName">Apellido</label>
          <input id="lastName" value={lastName} onChange={(e) => setLastName(e.target.value)} />

          <label htmlFor="email">Email</label>
          <input id="email" type="email" value={email} onChange={(e) => setEmail(e.target.value)} />

          {mode === "create" && (
            <>
              <label htmlFor="password">Contraseña</label>
              <div className="password-row">
                <input
                  id="password"
                  type={showPassword ? "text" : "password"}
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                />
                <button
                  type="button"
                  aria-label="Mostrar contraseña"
                  onMouseDown={() => setShowPassword(true)}
                  onMouseUp={() => setShowPassword(false)}
                  onMouseLeave={() => setShowPassword(false)}
                >
                  👁
                </button>
              </div>
              {password && (
                <p className="strength" data-acceptable={strength.acceptable}>
                  Fortaleza: {strength.label}
                </p>
              )}

              <label htmlFor="confirmation">Confirmar contraseña</label>
              <input
                id="confirmation"
                type={showPassword ? "text" : "password"}
                value={confirmation}
                onChange={(e) => setConfirmation(e.target.value)}
              />

              <label htmlFor="role">Rol</label>
              <select id="role" value={role} onChange={(e) => setRole(e.target.value)}>
                <option value="">Selecciona un rol…</option>
                {roles.map((r) => (
                  <option key={r} value={r}>
                    {r}
                  </option>
                ))}
              </select>
            </>
          )}

          {error && (
            <p role="alert" className="error">
              {error}
            </p>
          )}

          <div className="modal-actions">
            <button type="button" onClick={onClose}>
              Cancelar
            </button>
            <button type="submit" disabled={submitting}>
              {mode === "create" ? "Crear" : "Guardar"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
