import React, { useState, useEffect } from 'react';
import { Container, Row, Col, Spinner, Alert, Card, Badge } from 'react-bootstrap';
import { toast, Toaster } from 'react-hot-toast';
import { LeaveBalance, LeaveRequestForm, LeaveRequestList, ApprovalPanel } from '../components';
import { leaveAccountService, leaveRequestService } from '../services';
import { useUser } from '../context/UserContext';
import type { EmployeeAccount, LeaveRequest } from '../types';

export const Dashboard: React.FC = () => {
  const { currentUser } = useUser();
  const [accounts, setAccounts] = useState<EmployeeAccount[]>([]);
  const [myRequests, setMyRequests] = useState<LeaveRequest[]>([]);
  const [pendingRequests, setPendingRequests] = useState<LeaveRequest[]>([]);
  const [loading, setLoading] = useState(true);

  const [approvalModal, setApprovalModal] = useState<{
    show: boolean;
    request: LeaveRequest | null;
    action: 'approve' | 'reject';
  }>({ show: false, request: null, action: 'approve' });

  const loadData = async () => {
    if (!currentUser) return;
    
    setLoading(true);
    try {
      // Load leave balances
      try {
        const accs = await leaveAccountService.getAllByEmployee(currentUser.id);
        setAccounts(Array.isArray(accs) ? accs : []);
      } catch (error) {
        console.error('Failed to load leave accounts:', error);
      }

      // Load my requests
      try {
        const requests = await leaveRequestService.getByEmployee(currentUser.id);
        setMyRequests(Array.isArray(requests) ? requests : []);
      } catch (error) {
        console.error('Failed to load my requests:', error);
        setMyRequests([]);
      }

      // Load pending requests for approval (if manager)
      if (currentUser.isManager) {
        try {
          const pending = await leaveRequestService.getPending();
          setPendingRequests((Array.isArray(pending) ? pending : []).filter(r => r.status === 'Submitted' || r.status === 'AwaitingReview'));
        } catch (error) {
          console.error('Failed to load pending requests:', error);
          setPendingRequests([]);
        }
      }
    } catch (error) {
      toast.error('Failed to load dashboard data');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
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
        <p className="mt-3 text-muted">Loading dashboard...</p>
      </Container>
    );
  }

  return (
    <>
      <Toaster position="top-right" />
      
      <Container>
        <div className="d-flex justify-content-between align-items-center mb-4">
          <div>
            <h1 className="mb-0 fw-bold">Dashboard</h1>
            <p className="text-muted">Welcome back, {currentUser.name}</p>
          </div>
          {accounts.length > 0 && (
            <LeaveRequestForm 
              employeeId={currentUser.id} 
              onSuccess={loadData}
            />
          )}
        </div>

        <Row className="g-4">
          {/* Leave Balance Cards */}
          <Col lg={4}>
            {accounts.length > 0 ? (
              <div className="d-flex flex-column gap-4">
                {accounts.map(acc => (
                  <LeaveBalance key={acc.id} account={acc} />
                ))}
              </div>
            ) : (
              <Alert variant="info" className="h-100 d-flex flex-column justify-content-center border-0 shadow-sm">
                <Alert.Heading><i className="bi bi-info-circle me-2"></i>No Leave Account</Alert.Heading>
                <p className="mb-0">
                  A leave account hasn't been created for you yet. 
                  Please contact HR to set up your leave balance.
                </p>
              </Alert>
            )}
          </Col>

          {/* Stats Summary */}
          <Col lg={8}>
            <Row className="g-4 h-100">
              <Col md={6}>
                <Card className="border-0 shadow-sm h-100 bg-primary text-white">
                  <Card.Body className="d-flex flex-column justify-content-center p-4">
                    <h6 className="text-white-50 text-uppercase mb-2">My Requests</h6>
                    <div className="d-flex align-items-end">
                      <h2 className="mb-0 fw-bold">{myRequests.length}</h2>
                      <span className="ms-2 mb-1">Total submitted</span>
                    </div>
                  </Card.Body>
                </Card>
              </Col>
              <Col md={6}>
                <Card className="border-0 shadow-sm h-100 bg-warning">
                  <Card.Body className="d-flex flex-column justify-content-center p-4">
                    <h6 className="text-dark-50 text-uppercase mb-2">Pending Action</h6>
                    <div className="d-flex align-items-end">
                      <h2 className="mb-0 fw-bold">{pendingRequests.length}</h2>
                      <span className="ms-2 mb-1">Awaiting review</span>
                    </div>
                  </Card.Body>
                </Card>
              </Col>
              
              <Col md={12}>
                <div className="d-flex justify-content-between align-items-center mb-3 mt-2">
                  <h5 className="mb-0 fw-bold">Recent History</h5>
                  <small className="text-muted">Showing last 5 requests</small>
                </div>
                <LeaveRequestList requests={myRequests.slice(0, 5)} />
              </Col>
            </Row>
          </Col>

          {/* Pending Approvals Section (if any) */}
          {currentUser.isManager && pendingRequests.length > 0 && (
            <Col md={12} className="mt-4">
              <div className="d-flex justify-content-between align-items-center mb-3">
                <h5 className="mb-0 fw-bold text-danger">Action Required</h5>
                <Badge bg="danger" pill>{pendingRequests.length}</Badge>
              </div>
              <LeaveRequestList 
                requests={pendingRequests}
                showActions
                onApprove={handleApproveClick}
                onReject={handleRejectClick}
              />
            </Col>
          )}
        </Row>
      </Container>

      <ApprovalPanel
        request={approvalModal.request}
        approverId={currentUser.id}
        show={approvalModal.show}
        action={approvalModal.action}
        onClose={() => setApprovalModal({ show: false, request: null, action: 'approve' })}
        onCompleted={loadData}
      />
    </>
  );
};
