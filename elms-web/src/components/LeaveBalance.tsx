import React from 'react';
import { Card, ProgressBar, Badge } from 'react-bootstrap';
import type { EmployeeAccount } from '../types';

interface LeaveBalanceProps {
  account: EmployeeAccount;
}

export const LeaveBalance: React.FC<LeaveBalanceProps> = ({ account }) => {
  const currentBalance = account?.currentBalance ?? 0;
  const reservedBalance = account?.reservedBalance ?? 0;
  const availableBalance = currentBalance - reservedBalance;
  
  const utilizationPercentage = currentBalance > 0 
    ? ((currentBalance - availableBalance) / currentBalance) * 100 
    : 0;

  return (
    <Card className="shadow-sm">
      <Card.Header className="bg-primary text-white">
        <h5 className="mb-0">{account?.leaveType} Balance</h5>
      </Card.Header>
      <Card.Body>
        <div className="text-center mb-3">
          <h2 className="display-4 fw-bold text-primary">{availableBalance.toFixed(1)}</h2>
          <p className="text-muted mb-0">Available Days</p>
        </div>
        
        <div className="mb-3">
          <div className="d-flex justify-content-between mb-1">
            <span className="text-muted">Utilization</span>
            <span className="text-muted">{utilizationPercentage.toFixed(0)}%</span>
          </div>
          <ProgressBar 
            now={utilizationPercentage} 
            variant={utilizationPercentage > 80 ? 'danger' : utilizationPercentage > 50 ? 'warning' : 'success'}
            label={`${(currentBalance - availableBalance).toFixed(1)} / ${currentBalance.toFixed(1)}`}
          />
        </div>

        <div className="row text-center">
          <div className="col-6">
            <div className="p-2 bg-light rounded">
              <small className="text-muted d-block">Total Balance</small>
              <strong className="fs-5">{currentBalance.toFixed(1)}</strong>
            </div>
          </div>
          <div className="col-6">
            <div className="p-2 bg-light rounded">
              <small className="text-muted d-block">Reserved</small>
              <strong className="fs-5">{reservedBalance.toFixed(1)}</strong>
            </div>
          </div>
        </div>

        {account.ledgerEntries && account.ledgerEntries.length > 0 && (
          <div className="mt-3">
            <hr />
            <h6 className="text-muted">Recent Activity</h6>
            <div className="list-group list-group-flush">
              {account.ledgerEntries.slice(-5).reverse().map((entry) => (
                <div key={entry.id} className="list-group-item px-0">
                  <div className="d-flex justify-content-between align-items-center">
                    <div>
                      <Badge 
                        bg={entry.transactionType === 'ACCRUAL' ? 'success' : 
                            entry.transactionType === 'DEBIT' ? 'danger' : 
                            entry.transactionType === 'CREDIT' ? 'info' : 'secondary'}
                        className="me-2"
                      >
                        {entry.transactionType}
                      </Badge>
                      <span className="text-muted small">{entry.reason}</span>
                    </div>
                    <span className={`fw-bold ${entry.transactionType === 'ACCRUAL' || entry.transactionType === 'CREDIT' ? 'text-success' : 'text-danger'}`}>
                      {entry.transactionType === 'ACCRUAL' || entry.transactionType === 'CREDIT' ? '+' : '-'}{(entry.amount ?? 0).toFixed(1)}
                    </span>
                  </div>
                  <small className="text-muted">
                    {new Date(entry.createdAt).toLocaleDateString()}
                  </small>
                </div>
              ))}
            </div>
          </div>
        )}
      </Card.Body>
    </Card>
  );
};
