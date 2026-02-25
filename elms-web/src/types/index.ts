export interface User {
  id: string;
  name: string;
  role: 'employee' | 'manager';
  isManager: boolean;
}

export interface LeaveRequest {
  id: string;
  employeeId: string;
  leaveType: string;
  period: LeavePeriod;
  status: LeaveRequestStatus;
  remarks?: string;
  approvalSteps: ApprovalStep[];
  createdAt: string;
}

export interface LeavePeriod {
  startDate: string;
  endDate: string;
  workingDaysCount: number;
}

export type LeaveRequestStatus = 
  | 'Draft' 
  | 'Submitted' 
  | 'Approved' 
  | 'Rejected' 
  | 'Cancelled'
  | 'AwaitingReview';

export interface ApprovalStep {
  id: string;
  approverId?: string;
  stepOrder: number;
  status: 'Pending' | 'Approved' | 'Rejected';
  comment?: string;
  decidedAt?: string;
}

export interface EmployeeAccount {
  id: string;
  employeeId: string;
  leaveType: string;
  currentBalance: number;
  reservedBalance: number;
  version: string;
  ledgerEntries: LeaveLedgerEntry[];
}

export interface LeaveLedgerEntry {
  id: string;
  accountId: string;
  transactionType: 'ACCRUAL' | 'DEBIT' | 'CREDIT' | 'ADJUSTMENT';
  amount: number;
  correlationId?: string;
  reason?: string;
  createdAt: string;
}

export interface SubmitLeaveRequestDto {
  employeeId: string;
  leaveType: string;
  startDate: string;
  endDate: string;
  workingDaysCount: number;
  remarks?: string;
}

export interface ApproveLeaveRequestDto {
  requestId: string;
  approverId: string;
  comment?: string;
}

export interface ProblemDetails {
  type?: string;
  title: string;
  status: number;
  detail?: string;
  instance?: string;
  errors?: Record<string, string[]>;
}
