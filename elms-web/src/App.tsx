import React from 'react';
import { BrowserRouter, Routes, Route, Link, useLocation } from 'react-router-dom';
import { Navbar, Nav, Container } from 'react-bootstrap';
import { Dashboard, MyLeave, ManagerApprovals } from './pages';
import { EmployeePicker } from './components';
import { UserProvider } from './context/UserContext';
import 'bootstrap/dist/css/bootstrap.min.css';
import 'bootstrap-icons/font/bootstrap-icons.css';
import './App.css';

const Navigation: React.FC = () => {
  const location = useLocation();

  return (
    <Navbar bg="dark" variant="dark" expand="lg" className="shadow-sm sticky-top">
      <Container>
        <Navbar.Brand as={Link} to="/" className="fw-bold">
          <i className="bi bi-calendar-check-fill me-2 text-primary"></i>
          ELMS
        </Navbar.Brand>
        <Navbar.Toggle aria-controls="main-nav" />
        <Navbar.Collapse id="main-nav">
          <Nav className="me-auto">
            <Nav.Link 
              as={Link} 
              to="/" 
              active={location.pathname === '/'}
            >
              <i className="bi bi-grid-1x2-fill me-1"></i>
              Dashboard
            </Nav.Link>
            <Nav.Link 
              as={Link} 
              to="/my-leave" 
              active={location.pathname === '/my-leave'}
            >
              <i className="bi bi-calendar3 me-1"></i>
              My Leave
            </Nav.Link>
            <Nav.Link 
              as={Link} 
              to="/approvals" 
              active={location.pathname === '/approvals'}
            >
              <i className="bi bi-shield-check me-1"></i>
              Approvals
            </Nav.Link>
          </Nav>
          <Nav className="align-items-center">
            <div className="me-3">
              <EmployeePicker />
            </div>
          </Nav>
        </Navbar.Collapse>
      </Container>
    </Navbar>
  );
};

const App: React.FC = () => {
  return (
    <UserProvider>
      <BrowserRouter>
        <div className="app-container">
          <Navigation />
          <main className="main-content py-4">
            <Routes>
              <Route path="/" element={<Dashboard />} />
              <Route path="/my-leave" element={<MyLeave />} />
              <Route path="/approvals" element={<ManagerApprovals />} />
            </Routes>
          </main>
          <footer className="footer bg-white py-3 mt-auto">
            <Container className="text-center">
              <small className="text-muted">
                Enterprise Leave Management System © {new Date().getFullYear()}
              </small>
            </Container>
          </footer>
        </div>
      </BrowserRouter>
    </UserProvider>
  );
};

export default App;
