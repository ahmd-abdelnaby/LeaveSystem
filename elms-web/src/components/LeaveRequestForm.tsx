import React, { useState, useEffect } from 'react';
import { Form, Button, Modal, Row, Col } from 'react-bootstrap';
import { toast } from 'react-hot-toast';
import { leaveRequestService, leaveAccountService } from '../services';
import { ApiError } from '../services';
import type { EmployeeAccount } from '../types';

interface LeaveRequestFormProps {
  employeeId: string;
  leaveType?: string;
  onSuccess?: () => void;
}

export const LeaveRequestForm: React.FC<LeaveRequestFormProps> = ({ 
  employeeId, 
  leaveType: initialLeaveType,
  onSuccess 
}) => {
  const [showModal, setShowModal] = useState(false);
  const [accounts, setAccounts] = useState<EmployeeAccount[]>([]);
  const [selectedType, setSelectedType] = useState(initialLeaveType || '');
  const [startDate, setStartDate] = useState('');
  const [endDate, setEndDate] = useState('');
  const [remarks, setRemarks] = useState('');
  const [workingDaysCount, setWorkingDaysCount] = useState<number>(1);
  const [submitting, setSubmitting] = useState(false);
  const [loadingAccounts, setLoadingAccounts] = useState(false);

  useEffect(() => {
    if (showModal) {
      const fetchAccounts = async () => {
        setLoadingAccounts(true);
        try {
          const data = await leaveAccountService.getAllByEmployee(employeeId);
          setAccounts(data);
          if (data.length > 0 && !selectedType) {
            setSelectedType(data[0].leaveType);
          }
        } catch (error) {
          console.error('Failed to fetch leave accounts:', error);
        } finally {
          setLoadingAccounts(false);
        }
      };
      fetchAccounts();
    }
  }, [showModal, employeeId, selectedType]);

  useEffect(() => {
    if (initialLeaveType) {
      setSelectedType(initialLeaveType);
    }
  }, [initialLeaveType]);

  const calculateWorkingDays = (start: string, end: string) => {
    const startDate = new Date(start);
    const endDate = new Date(end);
    const diffTime = endDate.getTime() - startDate.getTime();
    const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24)) + 1;
    
    // Simple calculation - subtract weekends
    let workingDays = diffDays;
    const currentDate = new Date(startDate);
    while (currentDate <= endDate) {
      if (currentDate.getDay() === 0 || currentDate.getDay() === 6) {
        workingDays--;
      }
      currentDate.setDate(currentDate.getDate() + 1);
    }
    
    return Math.max(1, workingDays);
  };

  const handleDateChange = (field: 'start' | 'end', value: string) => {
    if (field === 'start') {
      setStartDate(value);
      if (endDate && value) {
        setWorkingDaysCount(calculateWorkingDays(value, endDate));
      }
    } else {
      setEndDate(value);
      if (startDate && value) {
        setWorkingDaysCount(calculateWorkingDays(startDate, value));
      }
    }
  };

  const handleSubmit = async () => {
    if (!selectedType) {
      toast.error('Please select a leave type');
      return;
    }
    if (!startDate || !endDate) {
      toast.error('Please select both start and end dates');
      return;
    }

    if (new Date(startDate) > new Date(endDate)) {
      toast.error('Start date cannot be after end date');
      return;
    }

    setSubmitting(true);
    try {
      await leaveRequestService.submit({
        employeeId,
        leaveType: selectedType,
        startDate: new Date(startDate).toISOString(),
        endDate: new Date(endDate).toISOString(),
        workingDaysCount,
        remarks: remarks || undefined,
      });
      
      toast.success('Leave request submitted successfully!');
      setShowModal(false);
      setStartDate('');
      setEndDate('');
      setRemarks('');
      setWorkingDaysCount(1);
      onSuccess?.();
    } catch (error) {
      if (error instanceof ApiError) {
        toast.error(error.details?.detail || error.message);
      } else {
        toast.error('Failed to submit leave request');
      }
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <>
      <Button variant="primary" onClick={() => setShowModal(true)}>
        <i className="bi bi-plus-circle me-2"></i>
        Request Leave
      </Button>

      <Modal show={showModal} onHide={() => setShowModal(false)} centered>
        <Modal.Header closeButton>
          <Modal.Title>Submit Leave Request</Modal.Title>
        </Modal.Header>
        <Modal.Body>
          <Form>
            <Form.Group className="mb-3">
              <Form.Label>Leave Type</Form.Label>
              {loadingAccounts ? (
                <Form.Control type="text" value="Loading accounts..." disabled />
              ) : accounts.length > 1 ? (
                <Form.Select 
                  value={selectedType} 
                  onChange={(e) => setSelectedType(e.target.value)}
                >
                  {accounts.map(acc => (
                    <option key={acc.id} value={acc.leaveType}>
                      {acc.leaveType} (Available: {(acc.currentBalance - acc.reservedBalance).toFixed(1)})
                    </option>
                  ))}
                </Form.Select>
              ) : (
                <Form.Control type="text" value={selectedType} disabled />
              )}
            </Form.Group>

            <Row>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>Start Date</Form.Label>
                  <Form.Control 
                    type="date" 
                    value={startDate}
                    onChange={(e) => handleDateChange('start', e.target.value)}
                    min={new Date().toISOString().split('T')[0]}
                  />
                </Form.Group>
              </Col>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>End Date</Form.Label>
                  <Form.Control 
                    type="date" 
                    value={endDate}
                    onChange={(e) => handleDateChange('end', e.target.value)}
                    min={startDate || new Date().toISOString().split('T')[0]}
                  />
                </Form.Group>
              </Col>
            </Row>

            <Form.Group className="mb-3">
              <Form.Label>Working Days</Form.Label>
              <Form.Control 
                type="number" 
                value={workingDaysCount} 
                disabled
                className="bg-light"
              />
              <Form.Text className="text-muted">
                Weekends are automatically excluded
              </Form.Text>
            </Form.Group>

            <Form.Group className="mb-3">
              <Form.Label>Remarks (Optional)</Form.Label>
              <Form.Control 
                as="textarea" 
                rows={3}
                value={remarks}
                onChange={(e) => setRemarks(e.target.value)}
                placeholder="Add any additional notes..."
              />
            </Form.Group>
          </Form>
        </Modal.Body>
        <Modal.Footer>
          <Button variant="secondary" onClick={() => setShowModal(false)}>
            Cancel
          </Button>
          <Button 
            variant="primary" 
            onClick={handleSubmit}
            disabled={submitting}
          >
            {submitting ? 'Submitting...' : 'Submit Request'}
          </Button>
        </Modal.Footer>
      </Modal>
    </>
  );
};
