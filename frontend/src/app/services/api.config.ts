/**
 * Centralized API Configuration
 * 
 * This file defines all API endpoints and the base URL.
 * 
 * UPDATE FOR C# BACKEND INTEGRATION:
 * - Change API_BASE_URL to your C# backend URL
 * - Update endpoint paths if they differ from Node.js backend
 * - Keep JWT authentication as-is (compatible with C# backend)
 * 
 * Example:
 * const API_BASE_URL = 'https://api.yourdomain.com' // or process.env.VITE_API_BASE_URL
 */

// Get API base URL from Vite environment variable, fallback to local dev server
const API_BASE_URL =
  (import.meta.env.VITE_API_BASE_URL as string | undefined) || 'http://localhost:4000';

// API Endpoints - Map these to your C# backend routes
export const API_ENDPOINTS = {
  // Authentication endpoints
  AUTH: {
    REGISTER: '/api/auth/register',        // POST - Register new user
    LOGIN: '/api/auth/login',              // POST - Login user
    ME: '/api/auth/me',                    // GET - Get current user
    VERIFY_EMAIL: '/api/auth/verify-email', // POST - Verify email
    RESEND_VERIFICATION: '/api/auth/resend-verification', // POST - Resend verification email
    REFRESH: '/api/auth/refresh',          // POST - Refresh JWT token (if implemented)
  },

  // Job endpoints
  JOBS: {
    LIST: '/api/jobs',                     // GET - List all jobs
    GET: (id: string) => `/api/jobs/${id}`, // GET - Get job by ID
    CREATE: '/api/jobs',                   // POST - Create job
    UPDATE: (id: string) => `/api/jobs/${id}`, // PUT/PATCH - Update job
    DELETE: (id: string) => `/api/jobs/${id}`, // DELETE - Delete job
    APPLICATIONS: (jobId: string) => `/api/jobs/${jobId}/applications`, // GET - List applications for a job
  },

  // Worker endpoints
  WORKERS: {
    GET: (id: string) => `/api/workers/${id}`, // GET - Get worker profile
    UPDATE: (id: string) => `/api/workers/${id}`, // PUT/PATCH - Update worker profile
    LIST: '/api/workers',                   // GET - List all workers
  },

  // Company endpoints
  COMPANIES: {
    GET: (id: string) => `/api/companies/${id}`, // GET - Get company profile
    UPDATE: (id: string) => `/api/companies/${id}`, // PUT/PATCH - Update company profile
    LIST: '/api/companies',                 // GET - List all companies
  },

  // Application endpoints
  APPLICATIONS: {
    LIST: '/api/applications',              // GET - List applications
    GET: (id: string) => `/api/applications/${id}`, // GET - Get application details
    CREATE: '/api/applications',            // POST - Create application
    UPDATE: (id: string) => `/api/applications/${id}`, // PUT/PATCH - Update application
  },

  // Health check
  HEALTH: '/api/health',                   // GET - Health check endpoint
};

/**
 * Get full API URL for an endpoint
 * @param endpoint - The endpoint path from API_ENDPOINTS
 * @returns Full URL to the API endpoint
 */
export function getApiUrl(endpoint: string): string {
  // Remove leading slash if present to avoid double slashes
  const path = endpoint.startsWith('/') ? endpoint : `/${endpoint}`;
  return `${API_BASE_URL}${path}`;
}

/**
 * Get API base URL
 * Useful for frontend to know which backend it's connected to
 */
export function getApiBaseUrl(): string {
  return API_BASE_URL;
}

// Export base URL for debugging/info purposes
export { API_BASE_URL };
