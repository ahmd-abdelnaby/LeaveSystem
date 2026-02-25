# ELMS Web Client

React-based web application for the Enterprise Leave Management System.

## Tech Stack

- **React 18** with TypeScript
- **Vite** - Build tool and dev server
- **React Router** - Client-side routing
- **Bootstrap 5** & **React Bootstrap** - UI components
- **Axios** - HTTP client
- **React Hot Toast** - Notifications

## Getting Started

### Prerequisites

- Node.js 18+ 
- npm or yarn

### Installation

```bash
# Install dependencies
npm install

# Create environment file
cp .env.example .env
```

### Configuration

Edit `.env` to configure the API URL:

```env
VITE_API_URL=http://localhost:5000/api
```

### Development

```bash
# Start development server
npm run dev
```

The app will be available at `http://localhost:5173`

### Build

```bash
# Production build
npm run build

# Preview production build
npm run preview
```

### Linting

```bash
npm run lint
```

## Project Structure

```
elms-web/
├── src/
│   ├── components/       # Reusable UI components
│   │   ├── LeaveBalance.tsx
│   │   ├── LeaveRequestForm.tsx
│   │   ├── LeaveRequestList.tsx
│   │   └── ApprovalPanel.tsx
│   ├── pages/           # Page components
│   │   ├── Dashboard.tsx
│   │   ├── MyLeave.tsx
│   │   └── ManagerApprovals.tsx
│   ├── services/        # API services
│   │   ├── api.ts
│   │   ├── leaveRequestService.ts
│   │   └── leaveAccountService.ts
│   ├── types/           # TypeScript types
│   │   └── index.ts
│   ├── hooks/           # Custom React hooks
│   ├── App.tsx          # Main app with routing
│   ├── App.css          # Global styles
│   └── main.tsx         # Entry point
├── .env.example         # Environment template
└── package.json
```

## Features

### Dashboard
- View leave balance at a glance
- Quick access to submit leave requests
- Pending approvals (for managers)
- Recent leave request history

### My Leave
- View all leave accounts (Annual, Sick, etc.)
- Submit new leave requests with automatic working days calculation
- Filter requests by status (All, Pending, Approved, Rejected)
- View leave balance utilization

### Manager Approvals
- View all pending leave requests awaiting approval
- Approve or reject requests with comments
- Request details with employee info and leave period

## API Integration

The application communicates with the ELMS WebAPI backend. Expected endpoints:

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/leave-accounts/:employeeId` | Get employee leave account |
| GET | `/leave-accounts/:employeeId/all` | Get all leave accounts |
| GET | `/leave-requests/employee/:id` | Get requests by employee |
| GET | `/leave-requests/pending` | Get pending requests |
| POST | `/leave-requests` | Submit new request |
| POST | `/leave-requests/:id/approve` | Approve request |
| POST | `/leave-requests/:id/reject` | Reject request |

## Mock Data

For development without a backend, the app uses a mock user ID:
- Employee ID: `123e4567-e89b-12d3-a456-426614174000`

In production, this should come from your authentication system.
