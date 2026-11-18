import type {
  AuthResponse,
  AuthUser,
  CalculationInputs,
  CalculationResult,
  LoginPayload,
  RegisterPayload,
  SaveSimulationPayload,
  Simulation
} from './types';

const API_BASE = (import.meta.env.VITE_API_URL ?? '').replace(/\/$/, '');

let accessToken: string | null = null;
let unauthorizedHandler: (() => void) | null = null;

export function setAccessToken(token: string | null): void {
  accessToken = token;
}

export function setUnauthorizedHandler(handler: (() => void) | null): void {
  unauthorizedHandler = handler;
}

export class ApiError extends Error {
  readonly status: number;

  constructor(message: string, status = 0) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
  }
}

interface RequestOptions {
  auth?: boolean;
}

async function request<T>(
  path: string,
  init?: RequestInit,
  options: RequestOptions = {}
): Promise<T> {
  const requiresAuth = options.auth ?? true;
  const headers: Record<string, string> = {
    'Content-Type': 'application/json'
  };

  if (requiresAuth && accessToken) {
    headers.Authorization = `Bearer ${accessToken}`;
  }

  let response: Response;

  try {
    response = await fetch(`${API_BASE}${path}`, {
      ...init,
      headers
    });
  } catch {
    throw new ApiError(
      'Não foi possível conectar à API. Verifique se o backend está rodando em http://localhost:5080.'
    );
  }

  if (!response.ok) {
    if (response.status === 401 && requiresAuth) {
      unauthorizedHandler?.();
    }

    throw new ApiError(await readError(response), response.status);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}

async function readError(response: Response): Promise<string> {
  try {
    const body = (await response.json()) as {
      errors?: Record<string, string[]>;
      message?: string;
      title?: string;
      detail?: string;
    };

    const firstError = body.errors ? Object.values(body.errors).flat()[0] : undefined;
    if (firstError) return firstError;
    if (body.message) return body.message;
    if (body.detail) return body.detail;
    if (response.status === 503) return 'Banco de dados indisponível. Verifique o MySQL.';
    return 'Não foi possível concluir a solicitação.';
  } catch {
    return response.status === 503
      ? 'Banco de dados indisponível. Verifique o MySQL.'
      : 'Não foi possível concluir a solicitação.';
  }
}

export function register(payload: RegisterPayload): Promise<AuthResponse> {
  return request<AuthResponse>(
    '/api/v1/auth/register',
    {
      method: 'POST',
      body: JSON.stringify(payload)
    },
    { auth: false }
  );
}

export function login(payload: LoginPayload): Promise<AuthResponse> {
  return request<AuthResponse>(
    '/api/v1/auth/login',
    {
      method: 'POST',
      body: JSON.stringify(payload)
    },
    { auth: false }
  );
}

export function getMe(): Promise<AuthUser> {
  return request<AuthUser>('/api/v1/auth/me');
}

export function calculate(
  inputs: CalculationInputs,
  signal?: AbortSignal
): Promise<CalculationResult> {
  return request<CalculationResult>('/api/v1/calculations', {
    method: 'POST',
    body: JSON.stringify(inputs),
    signal
  });
}

export function listSimulations(limit = 20): Promise<Simulation[]> {
  return request<Simulation[]>(`/api/v1/simulations?limit=${limit}`);
}

export function saveSimulation(payload: SaveSimulationPayload): Promise<Simulation> {
  return request<Simulation>('/api/v1/simulations', {
    method: 'POST',
    body: JSON.stringify(payload)
  });
}

export function deleteSimulation(id: string): Promise<void> {
  return request<void>(`/api/v1/simulations/${encodeURIComponent(id)}`, {
    method: 'DELETE'
  });
}
