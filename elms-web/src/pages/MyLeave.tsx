import React, { useState, useEffect } from 'react';
import { Container, Spinner, Alert, Row, Col, Button, ButtonGroup, Badge } from 'react-bootstrap';
import { Toaster } from 'react-hot-toast';
import { LeaveBalance, LeaveRequestForm, LeaveRequestList } from '../components';
import { leaveAccountService, leaveRequestService } from '../services';
import { useUser } from '../context/UserContext';
import type { EmployeeAccount, LeaveRequest } from '../types';

type FilterStatus = 'all' | 'pending' | 'approved' | 'rejected';

export const MyLeave: React.FC = () => {
  const { currentUser } = useUser();
  const [accounts, setAccounts] = useState<EmployeeAccount[]>([]);
  const [selectedAccount, setSelectedAccount] = useState<EmployeeAccount | null>(null);
  const [requests, setRequests] = useState<LeaveRequest[]>([]);
  const [filter, setFilter] = useState<FilterStatus>('all');
  const [loading, setLoading] = useState(true);

  const loadData = async () => {
    if (!currentUser) return;
    setLoading(true);
    try {
      // Load all leave accounts
      try {
        const accs = await leaveAccountService.getAllByEmployee(currentUser.id);
        const validatedAccs = Array.isArray(accs) ? accs : [];
        setAccounts(validatedAccs);
        if (validatedAccs.length > 0 && !selectedAccount) {
          setSelectedAccount(validatedAccs[0]);
        }
      } catch (error) {
        console.error('Failed to load accounts:', error);
        setAccounts([]);
      }

      // Load requests
      try {
        const reqs = await leaveRequestService.getByEmployee(currentUser.id);
        setRequests(Array.isArray(reqs) ? reqs : []);
      } catch (error) {
        console.error('Failed to load requests:', error);
        setRequests([]);
      }
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, [currentUser]);

  const filteredRequests = requests.filter(r => {
    if (filter === 'all') return true;
    if (filter === 'pending') return r.status === 'Submitted' || r.status === 'AwaitingReview' || r.status === 'Draft';
    if (filter === 'approved') return r.status === 'Approved';
    if (filter === 'rejected') return r.status === 'Rejected' || r.status === 'Cancelled';
    return true;
  });

  if (loading || !currentUser) {
    return (
      <Container className="py-5 text-center">
        <Spinner animation="border" variant="primary" />
        <p className="mt-3 text-muted">Loading...</p>
      </Container>
    );
  }

  return (
    <>
      <Toaster position="top-right" />
      
      <Container>
        <div className="d-flex justify-content-between align-items-center mb-4">
          <h1 className="mb-0 fw-bold">My Leave History</h1>
          {selectedAccount && (
            <LeaveRequestForm 
              employeeId={currentUser.id}
              leaveType={selectedAccount.leaveType}
              onSuccess={loadData}
            />
          )}
        </div>

        <Row className="g-4">
          {/* Leave Accounts Sidebar */}
          <Col lg={3}>
            <h5 className="mb-3 fw-bold">My Accounts</h5>
            {accounts.length > 0 ? (
              <div className="list-group shadow-sm border-0">
                {accounts.map(account => (
                  <button
                    key={account.id}
                    className={`list-group-item list-group-item-action border-0 mb-2 rounded p-3 ${
                      selectedAccount?.id === account.id ? 'active' : 'bg-white'
                    }`}
                    onClick={() => setSelectedAccount(account)}
                  >
                    <div className="d-flex w-100 justify-content-between align-items-center mb-1">
                      <h6 className="mb-0 fw-bold">{account.leaveType}</h6>
                      <Badge bg={selectedAccount?.id === account.id ? 'light' : 'primary'} text={selectedAccount?.id === account.id ? 'dark' : 'white'}>
                        {((account.currentBalance ?? 0) - (account.reservedBalance ?? 0)).toFixed(1)}
                      </Badge>
                    </div>
                    <small className={`${selectedAccount?.id === account.id ? 'text-white-50' : 'text-muted'}`}>
                      Available days
                    </small>
                  </button>
                ))}
              </div>
            ) : (
              <Alert variant="info" className="border-0 shadow-sm">
                <p className="mb-0 small">No accounts found.</p>
              </Alert>
            )}
          </Col>

          {/* Main Content */}
          <Col lg={9}>
            {selectedAccount && (
              <div className="mb-4">
                <LeaveBalance account={selectedAccount} />
              </div>
            )}

            {/* Filter Buttons */}
            <div className="d-flex justify-content-between align-items-center mb-3">
              <h5 className="mb-0 fw-bold">Requests</h5>
              <ButtonGroup className="shadow-sm">
                <Button 
                  variant={filter === 'all' ? 'dark' : 'white'}
                  size="sm"
                  onClick={() => setFilter('all')}
                >
                  All
                </Button>
                <Button 
                  variant={filter === 'pending' ? 'dark' : 'white'}
                  size="sm"
                  onClick={() => setFilter('pending')}
                >
                  Pending
                </Button>
                <Button 
                  variant={filter === 'approved' ? 'dark' : 'white'}
                  size="sm"
                  onClick={() => setFilter('approved')}
                >
                  Approved
                </Button>
                <Button 
                  variant={filter === 'rejected' ? 'dark' : 'white'}
                  size="sm"
                  onClick={() => setFilter('rejected')}
                >
                  Rejected
                </Button>
              </ButtonGroup>
            </div>

            <LeaveRequestList requests={filteredRequests} />
          </Col>
        </Row>
      </Container>
    </>
  );
};
