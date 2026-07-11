import { render, screen } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { AuditLogPage } from "./AuditLogPage";
import * as client from "../../api/client";

vi.mock("../../api/client", async (importActual) => {
  const actual = await importActual<typeof import("../../api/client")>();
  return { ...actual, getAuditLog: vi.fn() };
});

const mocked = vi.mocked(client);

describe("AuditLogPage (Iteración 13)", () => {
  beforeEach(() => vi.clearAllMocks());

  it("muestra las entradas del log de auditoría", async () => {
    mocked.getAuditLog.mockResolvedValue([
      {
        id: "1",
        actorUserId: "a",
        targetUserId: "b",
        action: "UserCreated",
        details: null,
        timestamp: "2026-07-11T10:00:00Z",
      },
    ]);

    render(<AuditLogPage />);

    expect(await screen.findByText("UserCreated")).toBeInTheDocument();
  });

  it("muestra un estado vacío cuando no hay entradas", async () => {
    mocked.getAuditLog.mockResolvedValue([]);
    render(<AuditLogPage />);
    expect(await screen.findByText(/sin entradas/i)).toBeInTheDocument();
  });
});
