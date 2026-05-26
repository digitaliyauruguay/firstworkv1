import { createContext, useContext, useEffect, useMemo, useState } from 'react';
import { authApi, AuthUser, LoginPayload, RegisterCompanyPayload, RegisterWorkerPayload, UserRole } from '../services/auth';

export type AuthStatus = 'idle' | 'loading' | 'authenticated' | 'unauthenticated';

export interface AuthContextValue {
  user: AuthUser | null;
  status: AuthStatus;
  login: (payload: LoginPayload) => Promise<AuthUser>;
  logout: () => void;
  registerWorker: (payload: RegisterWorkerPayload) => Promise<AuthUser>;
  registerCompany: (payload: RegisterCompanyPayload) => Promise<AuthUser>;
  refreshUser: () => Promise<AuthUser | null>;
  verifyEmail: () => Promise<AuthUser>;
  resendVerification: () => Promise<void>;
  updateUser: (user: AuthUser) => void;
}

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

const TOKEN_KEY = 'firstwork_token';
const USER_KEY = 'firstwork_user';

function getToken(): string | null {
  if (typeof window === 'undefined') {
    return null;
  }

  return localStorage.getItem(TOKEN_KEY);
}

function saveToken(token: string) {
  if (typeof window === 'undefined') {
    return;
  }

  localStorage.setItem(TOKEN_KEY, token);
}

function clearToken() {
  if (typeof window === 'undefined') {
    return;
  }

  localStorage.removeItem(TOKEN_KEY);
}

function saveUser(user: AuthUser) {
  if (typeof window === 'undefined') {
    return;
  }

  localStorage.setItem(USER_KEY, JSON.stringify(user));
}

function clearUser() {
  if (typeof window === 'undefined') {
    return;
  }

  localStorage.removeItem(USER_KEY);
}

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(null);
  const [status, setStatus] = useState<AuthStatus>('loading');

  const refreshUser = async () => {
    try {
      const response = await authApi.me();
      setUser(response.user);
      saveUser(response.user);
      setStatus('authenticated');
      return response.user;
    } catch (error) {
      clearToken();
      clearUser();
      setUser(null);
      setStatus('unauthenticated');
      return null;
    }
  };

  useEffect(() => {
    if (typeof window === 'undefined') {
      setStatus('unauthenticated');
      return;
    }

    const token = getToken();
    if (!token) {
      setStatus('unauthenticated');
      return;
    }

    refreshUser();
  }, []);

  const login = async ({ email, password }: LoginPayload) => {
    const response = await authApi.login({ email, password });
    saveToken(response.token);
    saveUser(response.user);
    setUser(response.user);
    setStatus('authenticated');
    return response.user;
  };

  const registerWorker = async (payload: RegisterWorkerPayload) => {
    const response = await authApi.registerWorker(payload);
    saveToken(response.token);
    saveUser(response.user);
    setUser(response.user);
    setStatus('authenticated');
    return response.user;
  };

  const registerCompany = async (payload: RegisterCompanyPayload) => {
    const response = await authApi.registerCompany(payload);
    saveToken(response.token);
    saveUser(response.user);
    setUser(response.user);
    setStatus('authenticated');
    return response.user;
  };

  const logout = () => {
    clearToken();
    clearUser();
    setUser(null);
    setStatus('unauthenticated');
  };

  const verifyEmail = async () => {
    const response = await authApi.verifyEmail();
    setUser(response.user);
    saveUser(response.user);
    return response.user;
  };

  const resendVerification = async () => {
    await authApi.resendVerification();
  };

  const updateUser = (nextUser: AuthUser) => {
    setUser(nextUser);
    saveUser(nextUser);
  };

  const value = useMemo(
    () => ({
      user,
      status,
      login,
      logout,
      registerWorker,
      registerCompany,
      refreshUser,
      verifyEmail,
      resendVerification,
      updateUser,
    }),
    [status, user]
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuthContext() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuthContext must be used within an AuthProvider');
  }
  return context;
}

