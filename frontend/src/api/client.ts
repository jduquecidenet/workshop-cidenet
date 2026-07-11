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

export interface PagedResult<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
}

export interface ListUsersParams {
  search?: string;
  role?: string;
  status?: string;
  page?: number;
}

export interface CreateUserInput {
  firstName: string;
  secondName?: string | null;
  lastName: string;
  email: string;
  password: string;
  passwordConfirmation: string;
  role: string;
}

export interface EditUserInput {
  firstName: string;
  secondName?: string | null;
  lastName: string;
  email: string;
}

export async function listUsers(params: ListUsersParams = {}): Promise<PagedResult<User>> {
  const query = new URLSearchParams();
  if (params.search) query.set("search", params.search);
  if (params.role) query.set("role", params.role);
  if (params.status) query.set("status", params.status);
  if (params.page) query.set("page", String(params.page));

  const suffix = query.toString() ? `?${query}` : "";
  const response = await request(`/api/users${suffix}`);
  if (!response.ok) {
    throw await readError(response);
  }
  return response.json();
}

export async function createUser(input: CreateUserInput): Promise<User> {
  const response = await request("/api/users", { method: "POST", body: JSON.stringify(input) });
  if (!response.ok) {
    throw await readError(response);
  }
  return response.json();
}

export async function updateUser(id: string, input: EditUserInput): Promise<User> {
  const response = await request(`/api/users/${id}`, { method: "PUT", body: JSON.stringify(input) });
  if (!response.ok) {
    throw await readError(response);
  }
  return response.json();
}

export async function deleteUser(id: string): Promise<void> {
  const response = await request(`/api/users/${id}`, { method: "DELETE" });
  if (!response.ok) {
    throw await readError(response);
  }
}

export async function changeUserStatus(id: string, status: string): Promise<void> {
  const response = await request(`/api/users/${id}/status`, {
    method: "PATCH",
    body: JSON.stringify({ status }),
  });
  if (!response.ok) {
    throw await readError(response);
  }
}

export async function listRoles(): Promise<string[]> {
  const response = await request("/api/roles");
  if (!response.ok) {
    throw await readError(response);
  }
  const roles = (await response.json()) as { name: string }[];
  return roles.map((r) => r.name);
}

export interface PermissionRow {
  role: string;
  resource: string;
  canCreate: boolean;
  canRead: boolean;
  canUpdate: boolean;
  canDelete: boolean;
}

export interface AuditEntry {
  id: string;
  actorUserId?: string | null;
  targetUserId?: string | null;
  action: string;
  details?: string | null;
  timestamp: string;
}

export async function getPermissions(): Promise<PermissionRow[]> {
  const response = await request("/api/permissions");
  if (!response.ok) {
    throw await readError(response);
  }
  return response.json();
}

export async function updatePermission(
  role: string,
  resource: string,
  action: string,
  allowed: boolean,
): Promise<void> {
  const response = await request("/api/permissions", {
    method: "PUT",
    body: JSON.stringify({ role, resource, action, allowed }),
  });
  if (!response.ok) {
    throw await readError(response);
  }
}

export async function updateOwnProfile(input: EditUserInput): Promise<User> {
  const response = await request("/api/me", { method: "PUT", body: JSON.stringify(input) });
  if (!response.ok) {
    throw await readError(response);
  }
  return response.json();
}

export async function getAuditLog(): Promise<AuditEntry[]> {
  const response = await request("/api/audit-log");
  if (!response.ok) {
    throw await readError(response);
  }
  return response.json();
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
