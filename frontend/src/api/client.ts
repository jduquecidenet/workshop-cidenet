// Base relativa: en el navegador las peticiones van al mismo origen (el dev server de Vite)
// que hace de proxy hacia el API, de modo que la cookie de sesión es same-origin.
const API_BASE_URL = import.meta.env.VITE_API_URL ?? "";

export class ApiError extends Error {
  readonly status: number;
  readonly field?: string;

  constructor(status: number, message: string, field?: string) {
    super(message);
    this.name = "ApiError";
    this.status = status;
    this.field = field;
  }
}

export interface User {
  id: string;
  firstName: string;
  secondName?: string | null;
  lastName: string;
  email: string;
  role: string;
  status: string;
}

export type SessionResult =
  | { state: "authenticated"; user: User }
  | { state: "mustChange" }
  | { state: "none" };

async function request(path: string, init?: RequestInit): Promise<Response> {
  return fetch(`${API_BASE_URL}${path}`, {
    ...init,
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
      ...(init?.headers ?? {}),
    },
  });
}

async function readError(response: Response): Promise<ApiError> {
  let message = "Ocurrió un error.";
  let field: string | undefined;
  try {
    const body = await response.json();
    if (body?.message) message = body.message;
    if (body?.field) field = body.field;
  } catch {
    // sin cuerpo JSON
  }
  return new ApiError(response.status, message, field);
}

export async function checkHealth(): Promise<{ status: string }> {
  const response = await request("/health");
  if (!response.ok) {
    throw new Error(`Health check failed: ${response.status}`);
  }
  return response.json();
}

export async function login(
  email: string,
  password: string,
): Promise<{ mustChangePassword: boolean; role: string }> {
  const response = await request("/api/auth/login", {
    method: "POST",
    body: JSON.stringify({ email, password }),
  });
  if (!response.ok) {
    throw await readError(response);
  }
  return response.json();
}

export async function logout(): Promise<void> {
  await request("/api/auth/logout", { method: "POST" });
}

export async function changePassword(
  currentPassword: string,
  newPassword: string,
  confirmation: string,
): Promise<void> {
  const response = await request("/api/me/change-password", {
    method: "POST",
    body: JSON.stringify({ currentPassword, newPassword, confirmation }),
  });
  if (!response.ok) {
    throw await readError(response);
  }
}

/// Detecta el estado de la sesión a partir de GET /api/me:
/// 200 → autenticado; 403 → sesión válida pero con cambio de contraseña pendiente; resto → sin sesión.
export async function fetchSession(): Promise<SessionResult> {
  const response = await request("/api/me");
  if (response.ok) {
    return { state: "authenticated", user: (await response.json()) as User };
  }
  if (response.status === 403) {
    return { state: "mustChange" };
  }
  return { state: "none" };
}
