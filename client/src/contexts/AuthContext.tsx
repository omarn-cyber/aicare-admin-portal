import React, { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import { apiClient } from '@/lib/api';

interface User {
  userId: number;
  username: string;
  email: string;
  fullName: string;
  facilityId?: number;
  roles: string[];
}

interface AuthContextType {
  user: User | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (username: string, password: string) => Promise<void>;
  logout: () => void;
  refreshToken: () => Promise<void>;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  // Check for existing session on mount
  useEffect(() => {
    const token = localStorage.getItem('auth_token');
    const userStr = localStorage.getItem('user');
    
    if (token && userStr) {
      try {
        const userData = JSON.parse(userStr);
        setUser(userData);
      } catch (error) {
        console.error('Failed to parse user data:', error);
        localStorage.removeItem('auth_token');
        localStorage.removeItem('user');
      }
    } else {
      // TEMPORARY: Auto-login for testing
      const mockUser = {
        userId: 1,
        username: 'admin',
        email: 'admin@aicare.sa',
        fullName: 'System Administrator',
        roles: ['Admin']
      };
      const mockToken = 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxIiwidW5pcXVlX25hbWUiOiJhZG1pbiIsImVtYWlsIjoiYWRtaW5AYWljYXJlLmNvbSIsImp0aSI6IjJhMmIwMDEzLWEzMDQtNGQyZC04MzVhLWM0OTZmNWFiMmZmYSIsImZ1bGxOYW1lIjoiQWRtaW4gVXNlciIsImV4cCI6MTc2MzY1MzcyMywiaXNzIjoiQUlDYXJlLkFQSSIsImF1ZCI6IkFJQ2FyZS5DbGllbnQifQ.Oxdkl2x9hjzcDxm5QiItybmc_YIOBWJJZalLV4FFsek';
      localStorage.setItem('auth_token', mockToken);
      localStorage.setItem('user', JSON.stringify(mockUser));
      setUser(mockUser);
    }
    
    setIsLoading(false);
  }, []);

  // Set up token refresh interval
  useEffect(() => {
    if (!user) return;

    // Refresh token every 50 minutes (assuming 60-minute token expiry)
    const interval = setInterval(() => {
      refreshToken();
    }, 50 * 60 * 1000);

    return () => clearInterval(interval);
  }, [user]);

  const login = async (username: string, password: string) => {
    try {
      const response = await apiClient.post('/api/auth/login', {
        username,
        password,
      });

      const { token, refreshToken: refresh, user: userData } = response.data;

      // Store tokens and user data
      localStorage.setItem('auth_token', token);
      localStorage.setItem('refresh_token', refresh);
      localStorage.setItem('user', JSON.stringify(userData));

      setUser(userData);
    } catch (error: any) {
      console.error('Login failed:', error);
      throw new Error(error.response?.data?.message || 'Login failed');
    }
  };

  const logout = () => {
    localStorage.removeItem('auth_token');
    localStorage.removeItem('refresh_token');
    localStorage.removeItem('user');
    setUser(null);
  };

  const refreshToken = async () => {
    try {
      const refresh = localStorage.getItem('refresh_token');
      if (!refresh) {
        logout();
        return;
      }

      const response = await apiClient.post('/api/auth/refresh', {
        refreshToken: refresh,
      });

      const { token, refreshToken: newRefresh } = response.data;

      localStorage.setItem('auth_token', token);
      localStorage.setItem('refresh_token', newRefresh);
    } catch (error) {
      console.error('Token refresh failed:', error);
      logout();
    }
  };

  const value: AuthContextType = {
    user,
    isAuthenticated: !!user,
    isLoading,
    login,
    logout,
    refreshToken,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}
