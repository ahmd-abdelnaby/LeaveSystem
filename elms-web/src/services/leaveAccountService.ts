import { api, ApiError } from './api';
import type { EmployeeAccount } from '../types';

export const leaveAccountService = {
  async getByEmployee(employeeId: string, leaveType?: string): Promise<EmployeeAccount> {
    try {
      const url = leaveType 
        ? `/EmployeeAccounts/${employeeId}/balance?leaveType=${leaveType}`
        : `/EmployeeAccounts/${employeeId}/balance`;
      const response = await api.get<EmployeeAccount>(url);
      return response.data;
    } catch (error) {
      throw ApiError.fromAxiosError(error as any);
    }
  },

  async getAllByEmployee(employeeId: string): Promise<EmployeeAccount[]> {
    try {
      const response = await api.get<EmployeeAccount[]>(`/EmployeeAccounts/${employeeId}/all`);
      return response.data;
    } catch (error) {
      throw ApiError.fromAxiosError(error as any);
    }
  },

  async getAllEmployees(): Promise<{id: string, name: string}[]> {
    try {
      const response = await api.get<{id: string, name: string}[]>('/EmployeeAccounts');
      return response.data;
    } catch (error) {
      throw ApiError.fromAxiosError(error as any);
    }
  },
};
