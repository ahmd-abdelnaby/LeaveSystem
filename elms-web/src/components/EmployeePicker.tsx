import React, { useState, useEffect } from 'react';
import { Dropdown, Spinner } from 'react-bootstrap';
import { useUser } from '../context/UserContext';
import { leaveAccountService } from '../services';

export const EmployeePicker: React.FC = () => {
  const { currentUser, setCurrentUser } = useUser();
  const [employees, setEmployees] = useState<{id: string, name: string}[]>([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    const fetchEmployees = async () => {
      setLoading(true);
      try {
        const data = await leaveAccountService.getAllEmployees();
        setEmployees(data);
      } catch (error) {
        console.error('Failed to fetch employees:', error);
      } finally {
        setLoading(false);
      }
    };
    fetchEmployees();
  }, []);

  const handleSelect = (employeeId: string) => {
    const emp = employees.find(e => e.id === employeeId);
    if (emp) {
      setCurrentUser({
        id: emp.id,
        name: emp.name,
        role: 'manager', // For demo, everyone is a manager
        isManager: true,
      });
      window.location.reload(); // Quick way to reset all states
    }
  };

  return (
    <Dropdown className="d-inline-block">
      <Dropdown.Toggle variant="outline-light" id="dropdown-employee" size="sm">
        <i className="bi bi-person-fill me-1"></i>
        {currentUser?.name || 'Select User'}
      </Dropdown.Toggle>

      <Dropdown.Menu>
        <Dropdown.Header>Switch Active User</Dropdown.Header>
        {loading ? (
          <div className="text-center py-2">
            <Spinner animation="border" size="sm" />
          </div>
        ) : (
          employees.map(emp => (
            <Dropdown.Item 
              key={emp.id} 
              active={currentUser?.id === emp.id}
              onClick={() => handleSelect(emp.id)}
            >
              {emp.name}
            </Dropdown.Item>
          ))
        )}
      </Dropdown.Menu>
    </Dropdown>
  );
};
