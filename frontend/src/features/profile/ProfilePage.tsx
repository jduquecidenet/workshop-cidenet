import { useState, type FormEvent } from "react";
import { ApiError, changePassword, updateOwnProfile, type User } from "../../api/client";

interface Props {
  user: User;
}

export function ProfilePage({ user }: Props) {
  const [firstName, setFirstName] = useState(user.firstName);
  const [secondName, setSecondName] = useState(user.secondName ?? "");
  const [lastName, setLastName] = useState(user.lastName);
  const [email, setEmail] = useState(user.email);
  const [profileMsg, setProfileMsg] = useState<string | null>(null);

  const [current, setCurrent] = useState("");
  const [next, setNext] = useState("");
  const [confirmation, setConfirmation] = useState("");
  const [passwordMsg, setPasswordMsg] = useState<string | null>(null);

  async function saveProfile(event: FormEvent) {
    event.preventDefault();
    setProfileMsg(null);
    try {
      await updateOwnProfile({ firstName, secondName: secondName || null, lastName, email });
      setProfileMsg("Perfil actualizado.");
    } catch (err) {
      setProfileMsg(err instanceof ApiError ? err.message : "No se pudo actualizar el perfil.");
    }
  }

  async function savePassword(event: FormEvent) {
    event.preventDefault();
    setPasswordMsg(null);
    try {
      await changePassword(current, next, confirmation);
      setPasswordMsg("Contraseña actualizada.");
      setCurrent("");
      setNext("");
      setConfirmation("");
    } catch (err) {
      setPasswordMsg(err instanceof ApiError ? err.message : "No se pudo cambiar la contraseña.");
    }
  }

  return (
    <section>
      <h2>Mi perfil</h2>

      <form onSubmit={saveProfile} noValidate>
        <label htmlFor="firstName">Nombre</label>
        <input id="firstName" value={firstName} onChange={(e) => setFirstName(e.target.value)} />

        <label htmlFor="secondName">Segundo nombre (opcional)</label>
        <input id="secondName" value={secondName} onChange={(e) => setSecondName(e.target.value)} />

        <label htmlFor="lastName">Apellido</label>
        <input id="lastName" value={lastName} onChange={(e) => setLastName(e.target.value)} />

        <label htmlFor="email">Email</label>
        <input id="email" type="email" value={email} onChange={(e) => setEmail(e.target.value)} />

        {profileMsg && <p role="status">{profileMsg}</p>}
        <button type="submit">Guardar perfil</button>
      </form>

      <h3>Cambiar contraseña</h3>
      <form onSubmit={savePassword} noValidate>
        <label htmlFor="current-password">Contraseña actual</label>
        <input id="current-password" type="password" value={current} onChange={(e) => setCurrent(e.target.value)} />

        <label htmlFor="new-password">Nueva contraseña</label>
        <input id="new-password" type="password" value={next} onChange={(e) => setNext(e.target.value)} />

        <label htmlFor="confirm-password">Confirmar contraseña</label>
        <input id="confirm-password" type="password" value={confirmation} onChange={(e) => setConfirmation(e.target.value)} />

        {passwordMsg && <p role="status">{passwordMsg}</p>}
        <button type="submit">Cambiar contraseña</button>
      </form>
    </section>
  );
}
