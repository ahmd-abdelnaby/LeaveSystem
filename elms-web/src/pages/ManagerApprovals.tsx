import React, { useState, useEffect } from 'react';
import { Container, Spinner, Card } from 'react-bootstrap';
import { toast, Toaster } from 'react-hot-toast';
import { LeaveRequestList, ApprovalPanel } from '../components';
import { leaveRequestService } from '../services';
import { useUser } from '../context/UserContext';
import type { LeaveRequest } from '../types';

export const ManagerApprovals: React.FC = () => {
  const { currentUser } = useUser();
  const [pendingRequests, setPendingRequests] = useState<LeaveRequest[]>([]);
  const [loading, setLoading] = useState(true);

  const [approvalModal, setApprovalModal] = useState<{
    show: boolean;
    request: LeaveRequest | null;
    action: 'approve' | 'reject';
  }>({ show: false, request: null, action: 'approve' });

  const loadPendingRequests = async () => {
    if (!currentUser) return;
    setLoading(true);
    try {
      const pending = await leaveRequestService.getPending();
      const filtered = pending.filter(
        r => r.status === 'Submitted' || r.status === 'AwaitingReview'
      );
      setPendingRequests(filtered);
    } catch (error) {
      toast.error('Failed to load pending requests');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadPendingRequests();
  }, [currentUser]);

  const handleApproveClick = (request: LeaveRequest) => {
    setApprovalModal({ show: true, request, action: 'approve' });
  };

  const handleRejectClick = (request: LeaveRequest) => {
    setApprovalModal({ show: true, request, action: 'reject' });
  };

  if (loading || !currentUser) {
    return (
      <Container className="py-5 text-center">
        <Spinner animation="border" variant="primary" />
        <p className="mt-3 text-muted">Loading pending approvals...</p>
      </Container>
    );
  }

  return (
    <>
      <Toaster position="top-right" />
      
      <Container>
        <div className="d-flex justify-content-between align-items-center mb-4">
          <div>
            <h1 className="mb-0 fw-bold">Approvals</h1>
            <p className="text-muted">
              {pendingRequests.length} request{pendingRequests.length !== 1 ? 's' : ''} awaiting your action
            </p>
          </div>
        </div>

        {pendingRequests.length === 0 ? (
          <Card className="shadow-sm border-0 bg-light">
            <Card.Body className="text-center py-5">
              <i className="bi bi-check2-all display-1 text-success opacity-50 mb-3 d-block"></i>
              <h4 className="fw-bold">All Caught Up!</h4>
              <p className="text-muted mb-0 mx-auto" style={{maxWidth: '400px'}}>
                No pending leave requests require your attention right now. 
                You've processed all incoming requests.
              </p>
            </Card.Body>
          </Card>
        ) : (
          <LeaveRequestList 
            requests={pendingRequests}
            showActions
            onApprove={handleApproveClick}
            onReject={handleRejectClick}
          />
        )}
      </Container>

      <ApprovalPanel
        request={approvalModal.request}
        approverId={currentUser.id}
        show={approvalModal.show}
        action={approvalModal.action}
        onClose={() => setApprovalModal({ show: false, request: null, action: 'approve' })}
        onCompleted={loadPendingRequests}
      />
    </>
  );
};
