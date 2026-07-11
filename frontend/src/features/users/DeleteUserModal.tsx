import { useState } from "react";
import { ApiError, deleteUser, type User } from "../../api/client";

interface Props {
  target: User;
  onClose: () => void;
  onDeleted: () => void;
}

export function DeleteUserModal({ target, onClose, onDeleted }: Props) {
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  async function confirm() {
    setError(null);
    setSubmitting(true);
    try {
      await deleteUser(target.id);
      onDeleted();
    } catch (err) {
      // Ej.: último Admin o eliminación de la propia cuenta (409).
      setError(err instanceof ApiError ? err.message : "No se pudo eliminar el usuario.");
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div role="dialog" aria-modal="true" aria-label="Confirmar eliminación" className="modal">
      <div className="modal-card">
        <h2>Eliminar usuario</h2>
        <p>
          ¿Seguro que quieres eliminar a <strong>{target.firstName} {target.lastName}</strong> ({target.email}),
          con rol {target.role}?
        </p>
        {error && (
          <p role="alert" className="error">
            {error}
          </p>
        )}
        <div className="modal-actions">
          <button type="button" onClick={onClose}>
            Cancelar
          </button>
          <button type="button" className="danger" onClick={() => void confirm()} disabled={submitting}>
            Confirmar
          </button>
        </div>
      </div>
    </div>
  );
}
