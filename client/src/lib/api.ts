import axios from 'axios';

// Backend API base URL - configured via environment variable
const API_BASE_URL = import.meta.env.VITE_BACKEND_API_URL || 'https://5002-iax26udy7z22fneibs787-0719b532.manus-asia.computer';

// Create axios instance with default configuration
export const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: 30000, // 30 seconds
});

// Request interceptor to add auth token
apiClient.interceptors.request.use(
  (config) => {
    // TODO: Add JWT token from auth context/localStorage
    const token = localStorage.getItem('auth_token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

// Response interceptor for error handling
apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      // Handle unauthorized - redirect to login
      localStorage.removeItem('auth_token');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

// ============================================================
// API ENDPOINTS
// ============================================================

export const api = {
  // Dashboard & Analytics
  dashboard: {
    getOverview: () => apiClient.get('/api/admin/platformdashboard/overview'),
    getWorkflowExecutions: (params?: { startDate?: string; endDate?: string }) =>
      apiClient.get('/api/admin/platformdashboard/workflow-executions', { params }),
    getLlmUsage: (params?: { startDate?: string; endDate?: string; facilityId?: number }) =>
      apiClient.get('/api/admin/platformdashboard/llm-usage', { params }),
    getUilStats: () => apiClient.get('/api/admin/platformdashboard/uil-stats'),
    getRecentActivity: (limit = 50) =>
      apiClient.get('/api/admin/platformdashboard/recent-activity', { params: { limit } }),
    getHealth: () => apiClient.get('/api/admin/platformdashboard/health'),
  },

  // UIL - API Definitions
  apiDefinitions: {
    getAll: () => apiClient.get('/api/admin/apidefinitions'),
    getById: (id: string) => apiClient.get(`/api/admin/apidefinitions/${id}`),
    create: (data: any) => apiClient.post('/api/admin/apidefinitions', data),
    update: (id: string, data: any) => apiClient.put(`/api/admin/apidefinitions/${id}`, data),
    delete: (id: string) => apiClient.delete(`/api/admin/apidefinitions/${id}`),
  },

  // UIL - Integration Profiles
  integrationProfiles: {
    getAll: (params?: { facilityId?: number }) =>
      apiClient.get('/api/admin/integrationprofiles', { params }),
    getById: (id: string) => apiClient.get(`/api/admin/integrationprofiles/${id}`),
    create: (data: any) => apiClient.post('/api/admin/integrationprofiles', data),
    update: (id: string, data: any) => apiClient.put(`/api/admin/integrationprofiles/${id}`, data),
    delete: (id: string) => apiClient.delete(`/api/admin/integrationprofiles/${id}`),
  },

  // ACE Registry - Prompts
  prompts: {
    getAll: () => apiClient.get('/api/ace/prompts'),
    getById: (id: string) => apiClient.get(`/api/ace/prompts/${id}`),
    create: (data: any) => apiClient.post('/api/ace/prompts', data),
    update: (id: string, data: any) => apiClient.put(`/api/ace/prompts/${id}`, data),
    delete: (id: string) => apiClient.delete(`/api/ace/prompts/${id}`),
    getVersions: (promptId: string) => apiClient.get(`/api/ace/prompts/${promptId}/versions`),
    createVersion: (promptId: string, data: any) =>
      apiClient.post(`/api/ace/prompts/${promptId}/versions`, data),
  },

  // ACE Registry - Tools
  tools: {
    getAll: () => apiClient.get('/api/ace/tools'),
    getById: (id: string) => apiClient.get(`/api/ace/tools/${id}`),
    create: (data: any) => apiClient.post('/api/ace/tools', data),
    update: (id: string, data: any) => apiClient.put(`/api/ace/tools/${id}`, data),
    delete: (id: string) => apiClient.delete(`/api/ace/tools/${id}`),
  },

  // ACE Registry - Workflows
  workflows: {
    getAll: () => apiClient.get('/api/ace/aceworkflows'),
    getById: (id: string) => apiClient.get(`/api/ace/aceworkflows/${id}`),
    create: (data: any) => apiClient.post('/api/ace/aceworkflows', data),
    update: (id: string, data: any) => apiClient.put(`/api/ace/aceworkflows/${id}`, data),
    delete: (id: string) => apiClient.delete(`/api/ace/aceworkflows/${id}`),
    getSteps: (workflowId: string) => apiClient.get(`/api/ace/aceworkflows/${workflowId}/steps`),
    createStep: (workflowId: string, data: any) =>
      apiClient.post(`/api/ace/aceworkflows/${workflowId}/steps`, data),
  },

  // Workflow Assignments
  workflowAssignments: {
    getAll: (params?: { workflowId?: string; facilityId?: number; roleId?: number; userId?: number }) =>
      apiClient.get('/api/admin/workflowassignments', { params }),
    getById: (id: string) => apiClient.get(`/api/admin/workflowassignments/${id}`),
    create: (data: any) => apiClient.post('/api/admin/workflowassignments', data),
    update: (id: string, data: any) => apiClient.put(`/api/admin/workflowassignments/${id}`, data),
    delete: (id: string) => apiClient.delete(`/api/admin/workflowassignments/${id}`),
    bulkAssignToFacilities: (data: { workflowId: string; facilityIds: number[] }) =>
      apiClient.post('/api/admin/workflowassignments/bulk/facilities', data),
  },

  // Users (from existing backend)
  users: {
    getAll: () => apiClient.get('/api/users'),
    getById: (id: number) => apiClient.get(`/api/users/${id}`),
    create: (data: any) => apiClient.post('/api/users', data),
    update: (id: number, data: any) => apiClient.put(`/api/users/${id}`, data),
    delete: (id: number) => apiClient.delete(`/api/users/${id}`),
  },

  // Facilities (from existing backend)
  facilities: {
    getAll: () => apiClient.get('/api/facilities'),
    getById: (id: number) => apiClient.get(`/api/facilities/${id}`),
    create: (data: any) => apiClient.post('/api/facilities', data),
    update: (id: number, data: any) => apiClient.put(`/api/facilities/${id}`, data),
    delete: (id: number) => apiClient.delete(`/api/facilities/${id}`),
  },

  // Roles (from existing backend)
  roles: {
    getAll: () => apiClient.get('/api/roles'),
    getById: (id: number) => apiClient.get(`/api/roles/${id}`),
    create: (data: any) => apiClient.post('/api/roles', data),
    update: (id: number, data: any) => apiClient.put(`/api/roles/${id}`, data),
    delete: (id: number) => apiClient.delete(`/api/roles/${id}`),
  },

  // Audit Logs (from existing backend)
  auditLogs: {
    getAll: (params?: { startDate?: string; endDate?: string; userId?: number; actionType?: string }) =>
      apiClient.get('/api/audit', { params }),
  },

  // LLM Provider Configuration
  llmProviders: {
    getAll: () => apiClient.get('/api/providers/list'),
    getById: (id: string) => apiClient.get(`/api/providers/${id}`),
    create: (data: any) => apiClient.post('/api/providers', data),
    update: (id: string, data: any) => apiClient.put(`/api/providers/${id}`, data),
    delete: (id: string) => apiClient.delete(`/api/providers/${id}`),
  },
};
