import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { PermissionsPage } from "./PermissionsPage";
import * as client from "../../api/client";
import type { PermissionRow } from "../../api/client";

vi.mock("../../api/client", async (importActual) => {
  const actual = await importActual<typeof import("../../api/client")>();
  return { ...actual, getPermissions: vi.fn(), updatePermission: vi.fn() };
});

const mocked = vi.mocked(client);

function row(role: string, resource: string, c = false, r = false, u = false, d = false): PermissionRow {
  return { role, resource, canCreate: c, canRead: r, canUpdate: u, canDelete: d };
}

describe("PermissionsPage (Iteración 13)", () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mocked.getPermissions.mockResolvedValue([
      row("Admin", "Users", true, true, true, true),
      row("Editor", "Users", false, true, false, false),
      row("Editor", "Reports", true, true, true, true),
      row("Viewer", "Reports", false, true, false, false),
    ]);
  });

  it("muestra la matriz de permisos", async () => {
    render(<PermissionsPage role="Admin" />);
    expect(await screen.findByRole("table")).toBeInTheDocument();
    expect(screen.getByTestId("perm-Editor-Users-Read")).toBeChecked();
  });

  it("Admin puede activar/desactivar un permiso de un rol no-Admin", async () => {
    mocked.updatePermission.mockResolvedValue();
    render(<PermissionsPage role="Admin" />);
    await screen.findByRole("table");

    await userEvent.click(screen.getByTestId("perm-Editor-Reports-Create"));

    await waitFor(() =>
      expect(mocked.updatePermission).toHaveBeenCalledWith("Editor", "Reports", "Create", false),
    );
  });

  it("la columna Admin no es editable", async () => {
    render(<PermissionsPage role="Admin" />);
    await screen.findByRole("table");
    expect(screen.getByTestId("perm-Admin-Users-Delete")).toBeDisabled();
  });

  it("Editor ve la matriz en solo lectura", async () => {
    render(<PermissionsPage role="Editor" />);
    await screen.findByRole("table");
    expect(screen.getByTestId("perm-Editor-Reports-Create")).toBeDisabled();
  });
});
