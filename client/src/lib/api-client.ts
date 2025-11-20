import axios from 'axios';

const API_BASE_URL = 'http://localhost:5148/api';

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add auth token to requests
apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem('auth_token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// UIL Connector API
export interface UILConnector {
  id: number;
  externalId: string;
  name: string;
  apiType: string;
  baseUrl: string;
  description: string;
  provider: string;
  authType: string;
  defaultContentType: string;
  rateLimitPerHour: number;
  timeoutSeconds: number;
  maxRetries: number;
  retryBackoffStrategy: string;
  circuitBreakerEnabled: boolean;
  dataClassification: string;
  auditLoggingEnabled: boolean;
  tlsVersion: string;
  complianceTags: string[];
  documentationSource: string;
  completenessPercentage: number;
  missingFields: string[];
  aiSuggestions: string[];
  connectionTestPassed: boolean;
  lastTestedAt: string | null;
  status: string;
  isActive: boolean;
  endpoints: any[];
  createdAt: string;
  updatedAt: string | null;
  createdBy: string;
  updatedBy: string | null;
}

export interface CreateUILConnectorDto {
  name: string;
  apiType: string;
  baseUrl: string;
  description?: string;
  provider?: string;
  authType: string;
  encryptedCredentials?: string;
  dataClassification?: string;
  rateLimitPerHour?: number;
  timeoutSeconds?: number;
  endpoints?: any[];
  customParameters?: {
    name: string;
    value: string;
    location: string;
    required: boolean;
    description?: string;
  }[];
  documentation?: string;
  completenessPercentage?: number;
}

export const uilConnectorApi = {
  getAll: async (): Promise<UILConnector[]> => {
    const response = await apiClient.get('/uil-connectors');
    return response.data;
  },

  getById: async (id: number): Promise<UILConnector> => {
    const response = await apiClient.get(`/uil-connectors/${id}`);
    return response.data;
  },

  create: async (data: CreateUILConnectorDto): Promise<UILConnector> => {
    const response = await apiClient.post('/uil-connectors', data);
    return response.data;
  },

  update: async (id: number, data: Partial<CreateUILConnectorDto>): Promise<UILConnector> => {
    const response = await apiClient.put(`/uil-connectors/${id}`, data);
    return response.data;
  },

  delete: async (id: number): Promise<void> => {
    await apiClient.delete(`/uil-connectors/${id}`);
  },

  activate: async (id: number): Promise<UILConnector> => {
    const response = await apiClient.post(`/uil-connectors/${id}/activate`);
    return response.data;
  },

  deactivate: async (id: number): Promise<UILConnector> => {
    const response = await apiClient.post(`/uil-connectors/${id}/deactivate`);
    return response.data;
  },

  testConnection: async (id: number): Promise<{ success: boolean; message: string }> => {
    const response = await apiClient.post(`/uil-connectors/${id}/test`);
    return response.data;
  },
};

export default apiClient;
