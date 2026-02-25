import React from 'react';
import { Card, Badge, Table, Button } from 'react-bootstrap';
import type { LeaveRequest, LeaveRequestStatus } from '../types';

interface LeaveRequestListProps {
  requests: LeaveRequest[];
  onApprove?: (request: LeaveRequest) => void;
  onReject?: (request: LeaveRequest) => void;
  showActions?: boolean;
}

const getStatusVariant = (status: LeaveRequestStatus): string => {
  switch (status) {
    case 'Approved': return 'success';
    case 'Rejected': return 'danger';
    case 'Submitted': 
    case 'AwaitingReview': return 'warning';
    case 'Draft': return 'secondary';
    case 'Cancelled': return 'dark';
    default: return 'secondary';
  }
};

export const LeaveRequestList: React.FC<LeaveRequestListProps> = ({ 
  requests, 
  onApprove, 
  onReject,
  showActions = false 
}) => {
  if (requests.length === 0) {
    return (
      <Card className="shadow-sm">
        <Card.Body className="text-center py-5">
          <i className="bi bi-inbox display-4 text-muted"></i>
          <p className="text-muted mt-3 mb-0">No leave requests found</p>
        </Card.Body>
      </Card>
    );
  }

  return (
    <Card className="shadow-sm">
      <Card.Header>
        <h5 className="mb-0">Leave Requests</h5>
      </Card.Header>
      <Card.Body className="p-0">
        <Table responsive hover className="mb-0">
          <thead className="bg-light">
            <tr>
              <th>Employee</th>
              <th>Leave Type</th>
              <th>Start Date</th>
              <th>End Date</th>
              <th>Days</th>
              <th>Status</th>
              {showActions && <th className="text-end">Actions</th>}
            </tr>
          </thead>
          <tbody>
            {requests.map((request) => (
              <tr key={request.id}>
                <td>{request.employeeId.substring(0, 8)}...</td>
                <td>
                  <Badge bg="info">{request.leaveType}</Badge>
                </td>
                <td>{request.period?.startDate ? new Date(request.period.startDate).toLocaleDateString() : 'N/A'}</td>
                <td>{request.period?.endDate ? new Date(request.period.endDate).toLocaleDateString() : 'N/A'}</td>
                <td>{request.period?.workingDaysCount ?? 0}</td>
                <td>
                  <Badge bg={getStatusVariant(request.status)}>
                    {request.status}
                  </Badge>
                </td>
                {showActions && (
                  <td className="text-end">
                    {request.status === 'Submitted' || request.status === 'AwaitingReview' ? (
                      <>
                        <Button 
                          size="sm" 
                          variant="success" 
                          className="me-2"
                          onClick={() => onApprove?.(request)}
                        >
                          <i className="bi bi-check-lg"></i>
                        </Button>
                        <Button 
                          size="sm" 
                          variant="danger"
                          onClick={() => onReject?.(request)}
                        >
                          <i className="bi bi-x-lg"></i>
                        </Button>
                      </>
                    ) : (
                      <span className="text-muted">-</span>
                    )}
                  </td>
                )}
              </tr>
            ))}
          </tbody>
        </Table>
      </Card.Body>
    </Card>
  );
};
