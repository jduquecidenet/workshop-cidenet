import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from "react";
import * as client from "../../api/client";
import type { User } from "../../api/client";

type AuthStatus = "loading" | "authenticated" | "mustChange" | "anonymous";

interface AuthState {
  status: AuthStatus;
  user: User | null;
  login: (email: string, password: string) => Promise<void>;
  logout: () => Promise<void>;
  completePasswordChange: () => Promise<void>;
}

const AuthContext = createContext<AuthState | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [status, setStatus] = useState<AuthStatus>("loading");
  const [user, setUser] = useState<User | null>(null);

  const refresh = useCallback(async () => {
    const session = await client.fetchSession();
    if (session.state === "authenticated") {
      setUser(session.user);
      setStatus("authenticated");
    } else if (session.state === "mustChange") {
      setUser(null);
      setStatus("mustChange");
    } else {
      setUser(null);
      setStatus("anonymous");
    }
  }, []);

  useEffect(() => {
    void refresh();
  }, [refresh]);

  const login = useCallback(
    async (email: string, password: string) => {
      const result = await client.login(email, password);
      if (result.mustChangePassword) {
        setStatus("mustChange");
        setUser(null);
      } else {
        await refresh();
      }
    },
    [refresh],
  );

  const logout = useCallback(async () => {
    await client.logout();
    setUser(null);
    setStatus("anonymous");
  }, []);

  const completePasswordChange = useCallback(async () => {
    await refresh();
  }, [refresh]);

  const value = useMemo<AuthState>(
    () => ({ status, user, login, logout, completePasswordChange }),
    [status, user, login, logout, completePasswordChange],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthState {
  const ctx = useContext(AuthContext);
  if (!ctx) {
    throw new Error("useAuth debe usarse dentro de <AuthProvider>");
  }
  return ctx;
}
