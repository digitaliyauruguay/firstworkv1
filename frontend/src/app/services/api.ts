/**
 * Centralized API Client
 * 
 * All HTTP requests go through this module to ensure:
 * - Consistent JWT token handling
 * - Proper error handling
 * - Easy migration to C# backend
 * 
 * Configure the backend URL in: src/app/services/api.config.ts
 */

import { getApiUrl } from './api.config';

export interface APIError {
  message: string;
}

function getAccessToken(): string | null {
  if (typeof window === 'undefined') {
    return null;
  }
  return localStorage.getItem('firstwork_token');
}

export async function apiRequest<T>(path: string, init: RequestInit = {}): Promise<T> {
  const token = getAccessToken();
  const headers = new Headers(init.headers ?? {});

  if (!(init.body instanceof FormData)) {
    headers.set('Content-Type', 'application/json');
  }

  // Add JWT Bearer token to all requests
  if (token) {
    headers.set('Authorization', `Bearer ${token}`);
  }

  // Use full URL from configuration instead of relative /api path
  const url = getApiUrl(path);
  
  const response = await fetch(url, {
    ...init,
    headers,
  });

  const text = await response.text();
  const body = text ? JSON.parse(text) : null;

  if (!response.ok) {
    const errorMessage = body?.message || response.statusText || 'API request failed';
    throw new Error(errorMessage);
  }

  return body as T;
}

export function apiGet<T>(path: string) {
  return apiRequest<T>(path, { method: 'GET' });
}

export function apiPost<T>(path: string, data: unknown) {
  return apiRequest<T>(path, {
    method: 'POST',
    body: JSON.stringify(data),
  });
}

export function apiPut<T>(path: string, data: unknown) {
  return apiRequest<T>(path, {
    method: 'PUT',
    body: JSON.stringify(data),
  });
}

export function apiPatch<T>(path: string, data: unknown) {
  return apiRequest<T>(path, {
    method: 'PATCH',
    body: JSON.stringify(data),
  });
}

export function apiDelete<T>(path: string) {
  return apiRequest<T>(path, {
    method: 'DELETE',
  });
}
