import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode
} from 'react';
import {
  getMe,
  login as loginRequest,
  register as registerRequest,
  setAccessToken,
  setUnauthorizedHandler
} from './api/client';
import type { AuthResponse, AuthUser, LoginPayload, RegisterPayload } from './api/types';

const TOKEN_KEY = 'custo-dia:token';
const USER_KEY = 'custo-dia:usuario';

interface AuthContextValue {
  user: AuthUser | null;
  loading: boolean;
  login: (payload: LoginPayload) => Promise<void>;
  register: (payload: RegisterPayload) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextValue | null>(null);

function readStorage(key: string): string | null {
  try {
    return localStorage.getItem(key);
  } catch {
    return null;
  }
}

function writeStorage(key: string, value: string): void {
  try {
    localStorage.setItem(key, value);
  } catch {
    // A sessão continua apenas em memória.
  }
}

function clearStorage(): void {
  try {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
  } catch {
    // Sem armazenamento local, a sessão em memória já foi limpa.
  }
}

function readStoredUser(): AuthUser | null {
  const raw = readStorage(USER_KEY);
  if (!raw) return null;

  try {
    const candidate = JSON.parse(raw) as Partial<AuthUser>;
    if (
      typeof candidate.id === 'string' &&
      typeof candidate.name === 'string' &&
      typeof candidate.email === 'string'
    ) {
      return {
        id: candidate.id,
        name: candidate.name,
        email: candidate.email
      };
    }
  } catch {
    return null;
  }

  return null;
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(() =>
    readStorage(TOKEN_KEY) ? readStoredUser() : null
  );
  const [loading, setLoading] = useState(true);

  const clearSession = useCallback(() => {
    setAccessToken(null);
    setUser(null);
    clearStorage();
  }, []);

  useEffect(() => {
    const token = readStorage(TOKEN_KEY);
    if (!token) {
      setLoading(false);
      return;
    }

    setAccessToken(token);
    let active = true;

    getMe()
      .then((me) => {
        if (!active) return;
        setUser(me);
        writeStorage(USER_KEY, JSON.stringify(me));
      })
      .catch(() => {
        if (active) clearSession();
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, [clearSession]);

  useEffect(() => {
    setUnauthorizedHandler(() => {
      clearSession();
    });

    return () => setUnauthorizedHandler(null);
  }, [clearSession]);

  const applySession = useCallback((response: AuthResponse) => {
    setAccessToken(response.accessToken);
    setUser(response.user);
    writeStorage(TOKEN_KEY, response.accessToken);
    writeStorage(USER_KEY, JSON.stringify(response.user));
    setLoading(false);
  }, []);

  const login = useCallback(
    async (payload: LoginPayload) => {
      applySession(await loginRequest(payload));
    },
    [applySession]
  );

  const register = useCallback(
    async (payload: RegisterPayload) => {
      applySession(await registerRequest(payload));
    },
    [applySession]
  );

  const logout = useCallback(() => {
    clearSession();
    setLoading(false);
  }, [clearSession]);

  const value = useMemo<AuthContextValue>(
    () => ({ user, loading, login, register, logout }),
    [user, loading, login, register, logout]
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth precisa estar dentro de AuthProvider.');
  }
  return context;
}
