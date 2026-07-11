import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";
import App from "../../App";
import * as client from "../../api/client";

// Mock parcial: conserva la clase real ApiError y solo simula las funciones de red.
vi.mock("../../api/client", async (importActual) => {
  const actual = await importActual<typeof import("../../api/client")>();
  return {
    ...actual,
    login: vi.fn(),
    logout: vi.fn(),
    changePassword: vi.fn(),
    fetchSession: vi.fn(),
  };
});

const mocked = vi.mocked(client);

const adminUser = {
  id: "1",
  firstName: "Ada",
  lastName: "Admin",
  email: "ada.admin@cidenet.com.co",
  role: "Admin",
  status: "Active",
};

describe("Flujo de login (Iteración 11)", () => {
  beforeEach(() => {
    vi.clearAllMocks();
    // Por defecto, sin sesión al montar la app.
    mocked.fetchSession.mockResolvedValue({ state: "none" });
  });

  it("muestra el login cuando no hay sesión", async () => {
    render(<App />);
    expect(await screen.findByLabelText(/email/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/contraseña/i)).toBeInTheDocument();
  });

  it("inicia sesión con credenciales válidas y muestra el shell", async () => {
    mocked.login.mockResolvedValue({ mustChangePassword: false, role: "Admin" });
    mocked.fetchSession
      .mockResolvedValueOnce({ state: "none" })
      .mockResolvedValue({ state: "authenticated", user: adminUser });

    render(<App />);
    await userEvent.type(await screen.findByLabelText(/email/i), adminUser.email);
    await userEvent.type(screen.getByLabelText(/contraseña/i), "S3gur@Clave2026");
    await userEvent.click(screen.getByRole("button", { name: /iniciar sesión/i }));

    expect(await screen.findByRole("button", { name: /cerrar sesión/i })).toBeInTheDocument();
  });

  it("muestra un mensaje genérico ante credenciales inválidas", async () => {
    mocked.login.mockRejectedValue(new client.ApiError(401, "Email o contraseña incorrectos."));

    render(<App />);
    await userEvent.type(await screen.findByLabelText(/email/i), "x@cidenet.com.co");
    await userEvent.type(screen.getByLabelText(/contraseña/i), "malaClave1");
    await userEvent.click(screen.getByRole("button", { name: /iniciar sesión/i }));

    expect(await screen.findByText(/email o contraseña incorrectos/i)).toBeInTheDocument();
  });

  it("obliga a cambiar la contraseña cuando es temporal", async () => {
    mocked.login.mockResolvedValue({ mustChangePassword: true, role: "Admin" });

    render(<App />);
    await userEvent.type(await screen.findByLabelText(/email/i), adminUser.email);
    await userEvent.type(screen.getByLabelText(/contraseña/i), "Temp0r@l2026");
    await userEvent.click(screen.getByRole("button", { name: /iniciar sesión/i }));

    expect(await screen.findByLabelText(/nueva contraseña/i)).toBeInTheDocument();
  });

  it("tras cambiar la contraseña obligatoria muestra el shell", async () => {
    mocked.login.mockResolvedValue({ mustChangePassword: true, role: "Admin" });
    mocked.changePassword.mockResolvedValue();
    mocked.fetchSession
      .mockResolvedValueOnce({ state: "none" })
      .mockResolvedValue({ state: "authenticated", user: adminUser });

    render(<App />);
    await userEvent.type(await screen.findByLabelText(/email/i), adminUser.email);
    await userEvent.type(screen.getByLabelText(/contraseña/i), "Temp0r@l2026");
    await userEvent.click(screen.getByRole("button", { name: /iniciar sesión/i }));

    await userEvent.type(await screen.findByLabelText(/contraseña actual/i), "Temp0r@l2026");
    await userEvent.type(screen.getByLabelText(/nueva contraseña/i), "Nuev@Clave2026");
    await userEvent.type(screen.getByLabelText(/confirmar/i), "Nuev@Clave2026");
    await userEvent.click(screen.getByRole("button", { name: /cambiar contraseña/i }));

    expect(await screen.findByRole("button", { name: /cerrar sesión/i })).toBeInTheDocument();
  });

  it("cierra sesión y vuelve al login", async () => {
    mocked.fetchSession.mockResolvedValue({ state: "authenticated", user: adminUser });
    mocked.logout.mockResolvedValue();

    render(<App />);
    const logoutButton = await screen.findByRole("button", { name: /cerrar sesión/i });
    await userEvent.click(logoutButton);

    expect(await screen.findByLabelText(/email/i)).toBeInTheDocument();
  });
});
