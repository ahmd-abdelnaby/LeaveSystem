import React, { useState } from 'react';
import { Modal, Form, Button } from 'react-bootstrap';
import { toast } from 'react-hot-toast';
import type { LeaveRequest } from '../types';
import { leaveRequestService, ApiError } from '../services';

interface ApprovalPanelProps {
  request: LeaveRequest | null;
  approverId: string;
  show: boolean;
  action: 'approve' | 'reject';
  onClose: () => void;
  onCompleted: () => void;
}

export const ApprovalPanel: React.FC<ApprovalPanelProps> = ({
  request,
  approverId,
  show,
  action,
  onClose,
  onCompleted,
}) => {
  const [comment, setComment] = useState('');
  const [submitting, setSubmitting] = useState(false);

  const handleSubmit = async () => {
    if (!request) return;

    setSubmitting(true);
    try {
      if (action === 'approve') {
        await leaveRequestService.approve({
          requestId: request.id,
          approverId,
          comment: comment || undefined,
        });
        toast.success('Leave request approved!');
      } else {
        if (!comment.trim()) {
          toast.error('Please provide a reason for rejection');
          return;
        }
        await leaveRequestService.reject(request.id, approverId, comment);
        toast.success('Leave request rejected');
      }
      
      onCompleted();
      onClose();
      setComment('');
    } catch (error) {
      if (error instanceof ApiError) {
        toast.error(error.details?.detail || error.message);
      } else {
        toast.error('Failed to process request');
      }
    } finally {
      setSubmitting(false);
    }
  };

  if (!request) return null;

  return (
    <Modal show={show} onHide={onClose} centered>
      <Modal.Header closeButton>
        <Modal.Title>
          {action === 'approve' ? 'Approve' : 'Reject'} Leave Request
        </Modal.Title>
      </Modal.Header>
      <Modal.Body>
        <div className="mb-4">
          <h6>Request Details</h6>
          <div className="bg-light p-3 rounded">
            <div className="row mb-2">
              <div className="col-6 text-muted">Employee:</div>
              <div className="col-6 fw-bold">{request.employeeId.substring(0, 8)}...</div>
            </div>
            <div className="row mb-2">
              <div className="col-6 text-muted">Leave Type:</div>
              <div className="col-6">{request.leaveType}</div>
            </div>
            <div className="row mb-2">
              <div className="col-6 text-muted">Period:</div>
              <div className="col-6">
                {request.period?.startDate ? new Date(request.period.startDate).toLocaleDateString() : 'N/A'} - {request.period?.endDate ? new Date(request.period.endDate).toLocaleDateString() : 'N/A'}
              </div>
            </div>
            <div className="row">
              <div className="col-6 text-muted">Working Days:</div>
              <div className="col-6 fw-bold">{request.period?.workingDaysCount ?? 0}</div>
            </div>
            {request.remarks && (
              <>
                <hr />
                <div className="row">
                  <div className="col-12 text-muted">Remarks:</div>
                  <div className="col-12">{request.remarks}</div>
                </div>
              </>
            )}
          </div>
        </div>

        <Form>
          <Form.Group>
            <Form.Label>
              {action === 'approve' ? 'Comments (Optional)' : 'Reason for Rejection (Required)'}
            </Form.Label>
            <Form.Control 
              as="textarea" 
              rows={4}
              value={comment}
              onChange={(e) => setComment(e.target.value)}
              placeholder={action === 'approve' ? 'Add any comments...' : 'Please explain why this request is being rejected...'}
              isInvalid={action === 'reject' && !comment.trim()}
            />
            {action === 'reject' && !comment.trim() && (
              <Form.Control.Feedback type="invalid">
                A reason is required for rejection
              </Form.Control.Feedback>
            )}
          </Form.Group>
        </Form>
      </Modal.Body>
      <Modal.Footer>
        <Button variant="secondary" onClick={onClose}>
          Cancel
        </Button>
        <Button 
          variant={action === 'approve' ? 'success' : 'danger'}
          onClick={handleSubmit}
          disabled={submitting || (action === 'reject' && !comment.trim())}
        >
          {submitting ? 'Processing...' : (action === 'approve' ? 'Approve' : 'Reject')}
        </Button>
      </Modal.Footer>
    </Modal>
  );
};
