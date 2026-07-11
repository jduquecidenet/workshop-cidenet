import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { ProfilePage } from "./ProfilePage";
import * as client from "../../api/client";
import type { User } from "../../api/client";

vi.mock("../../api/client", async (importActual) => {
  const actual = await importActual<typeof import("../../api/client")>();
  return { ...actual, updateOwnProfile: vi.fn(), changePassword: vi.fn() };
});

const mocked = vi.mocked(client);

const me: User = {
  id: "1",
  firstName: "Ana",
  secondName: null,
  lastName: "Gomez",
  email: "ana.gomez@cidenet.com.co",
  role: "Viewer",
  status: "Active",
};

describe("ProfilePage (Iteración 13)", () => {
  beforeEach(() => vi.clearAllMocks());

  it("precarga los datos del usuario y no muestra el rol como editable", async () => {
    render(<ProfilePage user={me} />);
    expect(screen.getByLabelText(/^nombre/i)).toHaveValue("Ana");
    expect(screen.getByLabelText(/email/i)).toHaveValue("ana.gomez@cidenet.com.co");
    // El rol no aparece como campo editable.
    expect(screen.queryByLabelText(/rol/i)).not.toBeInTheDocument();
  });

  it("actualiza el propio perfil", async () => {
    mocked.updateOwnProfile.mockResolvedValue({ ...me, firstName: "Ana María" });
    render(<ProfilePage user={me} />);

    const nombre = screen.getByLabelText(/^nombre/i);
    await userEvent.clear(nombre);
    await userEvent.type(nombre, "Ana María");
    await userEvent.click(screen.getByRole("button", { name: /guardar perfil/i }));

    await waitFor(() =>
      expect(mocked.updateOwnProfile).toHaveBeenCalledWith(
        expect.objectContaining({ firstName: "Ana María", email: "ana.gomez@cidenet.com.co" }),
      ),
    );
  });

  it("cambia la propia contraseña", async () => {
    mocked.changePassword.mockResolvedValue();
    render(<ProfilePage user={me} />);

    await userEvent.type(screen.getByLabelText(/contraseña actual/i), "Actual@Clave1");
    await userEvent.type(screen.getByLabelText(/nueva contraseña/i), "Nuev@Clave2026");
    await userEvent.type(screen.getByLabelText(/confirmar/i), "Nuev@Clave2026");
    await userEvent.click(screen.getByRole("button", { name: /cambiar contraseña/i }));

    await waitFor(() =>
      expect(mocked.changePassword).toHaveBeenCalledWith("Actual@Clave1", "Nuev@Clave2026", "Nuev@Clave2026"),
    );
  });
});
