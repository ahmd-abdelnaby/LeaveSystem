import { api, ApiError } from './api';
import type { LeaveRequest, SubmitLeaveRequestDto, ApproveLeaveRequestDto } from '../types';

export const leaveRequestService = {
  async submit(data: SubmitLeaveRequestDto): Promise<string> {
    try {
      const response = await api.post<string>('/LeaveRequests', data);
      return response.data;
    } catch (error) {
      throw ApiError.fromAxiosError(error as any);
    }
  },

  async getById(id: string): Promise<LeaveRequest> {
    try {
      const response = await api.get<LeaveRequest>(`/LeaveRequests/${id}`);
      return response.data;
    } catch (error) {
      throw ApiError.fromAxiosError(error as any);
    }
  },

  async getPending(): Promise<LeaveRequest[]> {
    try {
      const response = await api.get<LeaveRequest[]>('/LeaveRequests/pending');
      return response.data;
    } catch (error) {
      throw ApiError.fromAxiosError(error as any);
    }
  },

  async getByEmployee(employeeId: string): Promise<LeaveRequest[]> {
    try {
      const response = await api.get<LeaveRequest[]>(`/LeaveRequests/employee/${employeeId}`);
      return response.data;
    } catch (error) {
      throw ApiError.fromAxiosError(error as any);
    }
  },

  async approve(data: ApproveLeaveRequestDto): Promise<string> {
    try {
      const response = await api.post<string>(`/LeaveRequests/${data.requestId}/approve`, {
        requestId: data.requestId,
        approverId: data.approverId,
        comment: data.comment,
      });
      return response.data;
    } catch (error) {
      throw ApiError.fromAxiosError(error as any);
    }
  },

  async reject(requestId: string, approverId: string, reason: string): Promise<string> {
    try {
      const response = await api.post<string>(`/LeaveRequests/${requestId}/reject`, {
        requestId: requestId,
        approverId,
        reason,
      });
      return response.data;
    } catch (error) {
      throw ApiError.fromAxiosError(error as any);
    }
  },
};
