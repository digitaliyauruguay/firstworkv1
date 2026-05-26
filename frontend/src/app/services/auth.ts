/**
 * Authentication Service
 * 
 * Handles all auth-related API calls using the centralized API client.
 * 
 * NOTE FOR C# BACKEND INTEGRATION:
 * If your C# backend uses different endpoint names or request/response formats,
 * update the endpoints in api.config.ts and adjust the payloads below accordingly.
 */

import { apiGet, apiPost } from './api';
import { API_ENDPOINTS } from './api.config';

export type UserRole = 'worker' | 'company' | 'admin';

export interface AuthUser {
  id: string;
  role: UserRole;
  email: string;
  name: string;
  approved: boolean;
  emailVerified: boolean;
}

export interface LoginPayload {
  email: string;
  password: string;
}

export interface RegisterWorkerPayload {
  role: 'worker';
  firstName: string;
  lastName: string;
  cedula: string;
  email: string;
  password: string;
  phone: string;
  address: string;
  location: string;
  age: number;
  availability: string;
  experience?: string;
  coverLetter?: string;
}

export interface RegisterCompanyPayload {
  role: 'company';
  companyName: string;
  representative: string;
  email: string;
  password: string;
  phone: string;
  address: string;
  location: string;
  rut?: string;
  description: string;
}

export interface AuthResponse {
  token: string;
  user: AuthUser;
}

export const authApi = {
  login(payload: LoginPayload) {
    return apiPost<AuthResponse>(API_ENDPOINTS.AUTH.LOGIN, payload);
  },

  registerWorker(payload: RegisterWorkerPayload) {
    return apiPost<AuthResponse>(API_ENDPOINTS.AUTH.REGISTER, payload);
  },

  registerCompany(payload: RegisterCompanyPayload) {
    return apiPost<AuthResponse>(API_ENDPOINTS.AUTH.REGISTER, payload);
  },

  me() {
    return apiGet<{ user: AuthUser }>(API_ENDPOINTS.AUTH.ME);
  },

  verifyEmail() {
    return apiPost<{ user: AuthUser }>(API_ENDPOINTS.AUTH.VERIFY_EMAIL, {});
  },

  resendVerification() {
    return apiPost<{ message: string }>(API_ENDPOINTS.AUTH.RESEND_VERIFICATION, {});
  },
};
