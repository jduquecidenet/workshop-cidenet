import { render, screen, waitFor, within } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { UsersPage } from "./UsersPage";
import * as client from "../../api/client";
import type { PagedResult, User } from "../../api/client";

vi.mock("../../api/client", async (importActual) => {
  const actual = await importActual<typeof import("../../api/client")>();
  return {
    ...actual,
    listUsers: vi.fn(),
    createUser: vi.fn(),
    updateUser: vi.fn(),
    deleteUser: vi.fn(),
    listRoles: vi.fn(),
  };
});

const mocked = vi.mocked(client);

function user(id: string, email: string, role = "Editor"): User {
  return { id, firstName: "Nombre", lastName: "Apellido", email, role, status: "Active" };
}

function page(items: User[]): PagedResult<User> {
  return { items, total: items.length, page: 1, pageSize: 25 };
}

describe("UsersPage (Iteración 12)", () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mocked.listRoles.mockResolvedValue(["Admin", "Editor", "Viewer"]);
    mocked.listUsers.mockResolvedValue(page([
      user("1", "juan.perez@cidenet.com.co"),
      user("2", "maria.lopez@cidenet.com.co", "Viewer"),
    ]));
  });

  it("muestra los usuarios del API en la tabla", async () => {
    render(<UsersPage role="Admin" />);
    expect(await screen.findByText("juan.perez@cidenet.com.co")).toBeInTheDocument();
    expect(screen.getByText("maria.lopez@cidenet.com.co")).toBeInTheDocument();
  });

  it("Admin ve el botón de nuevo usuario y las acciones por fila", async () => {
    render(<UsersPage role="Admin" />);
    expect(await screen.findByRole("button", { name: /nuevo usuario/i })).toBeInTheDocument();
    expect(screen.getAllByRole("button", { name: /editar/i })).toHaveLength(2);
    expect(screen.getAllByRole("button", { name: /eliminar/i })).toHaveLength(2);
  });

  it("Editor no ve acciones de gestión (solo lectura)", async () => {
    render(<UsersPage role="Editor" />);
    await screen.findByText("juan.perez@cidenet.com.co");
    expect(screen.queryByRole("button", { name: /nuevo usuario/i })).not.toBeInTheDocument();
    expect(screen.queryByRole("button", { name: /editar/i })).not.toBeInTheDocument();
  });

  it("la búsqueda consulta al API con el término", async () => {
    render(<UsersPage role="Admin" />);
    await screen.findByText("juan.perez@cidenet.com.co");

    await userEvent.type(screen.getByLabelText(/buscar/i), "juan");
    await userEvent.click(screen.getByRole("button", { name: /^buscar$/i }));

    await waitFor(() =>
      expect(mocked.listUsers).toHaveBeenLastCalledWith(expect.objectContaining({ search: "juan" })),
    );
  });

  it("crea un usuario desde el formulario", async () => {
    mocked.createUser.mockResolvedValue(user("3", "nueva.persona@cidenet.com.co"));
    render(<UsersPage role="Admin" />);
    await screen.findByText("juan.perez@cidenet.com.co");

    await userEvent.click(screen.getByRole("button", { name: /nuevo usuario/i }));

    const dialog = await screen.findByRole("dialog");
    await userEvent.type(within(dialog).getByLabelText(/^nombre/i), "Nueva");
    await userEvent.type(within(dialog).getByLabelText(/apellido/i), "Persona");
    await userEvent.type(within(dialog).getByLabelText(/email/i), "nueva.persona@cidenet.com.co");
    await userEvent.type(within(dialog).getByLabelText(/^contraseña/i), "S3gur@Clave2026");
    await userEvent.type(within(dialog).getByLabelText(/confirmar/i), "S3gur@Clave2026");
    await userEvent.selectOptions(within(dialog).getByLabelText(/rol/i), "Editor");
    await userEvent.click(within(dialog).getByRole("button", { name: /crear/i }));

    await waitFor(() => expect(mocked.createUser).toHaveBeenCalledTimes(1));
  });

  it("elimina un usuario tras confirmar en el modal", async () => {
    mocked.deleteUser.mockResolvedValue();
    render(<UsersPage role="Admin" />);
    await screen.findByText("juan.perez@cidenet.com.co");

    await userEvent.click(screen.getAllByRole("button", { name: /eliminar/i })[0]);

    const dialog = await screen.findByRole("dialog");
    expect(within(dialog).getByText(/juan.perez@cidenet.com.co/)).toBeInTheDocument();
    await userEvent.click(within(dialog).getByRole("button", { name: /confirmar/i }));

    await waitFor(() => expect(mocked.deleteUser).toHaveBeenCalledWith("1"));
  });
});
