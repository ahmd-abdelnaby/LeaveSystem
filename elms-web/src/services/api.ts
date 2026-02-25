import axios, { AxiosError } from 'axios';
import type { ProblemDetails } from '../types';

const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';

export const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

export class ApiError extends Error {
  status: number;
  details?: ProblemDetails;

  constructor(status: number, message: string, details?: ProblemDetails) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.details = details;
  }

  static fromAxiosError(error: AxiosError<ProblemDetails>): ApiError {
    const status = error.response?.status || 500;
    const details = error.response?.data;
    const message = details?.title || details?.detail || error.message || 'An unexpected error occurred';
    
    return new ApiError(status, message, details);
  }
}
