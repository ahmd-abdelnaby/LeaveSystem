# Business Analysis: Enterprise Leave Management System (ELMS)
## Version 1.0 (Baseline for Domain Modeling)

## 1. Executive Summary & Problem Statement
The ELMS is a mission-critical human capital management component designed to automate the lifecycle of employee absence. Current legacy processes fail due to **Policy Fragmentation** (manual tracking of local labor laws) and **Financial Liability Latency** (delayed reporting of accrued leave costs). ELMS will serve as the system of record for "Time-Off-Task," providing a unified rules engine to govern global compliance and operational continuity.

## 2. Strategic Goals & Business KPIs
*   **Liability Management:** 100% accuracy in "Accrued Leave Value" reporting for Finance.
*   **Operational Continuity:** 0% "Critical Team Understaffing" incidents via automated capacity guards.
*   **Process Efficiency:** Reduce the "Managerial Approval Load" by 50% through automated low-risk approvals.
*   **Regulatory Resilience:** Achieve < 24-hour turnaround for implementing new regional labor law changes via the Policy Engine.

## 3. Expanded Stakeholder Matrix
| Persona | Key Interest | Data Requirement |
| :--- | :--- | :--- |
| **Employees** | Frictionless planning | Real-time balance & accrual transparency. |
| **Managers** | Team capacity | Capacity heatmaps & "Skip-Level" delegation. |
| **Finance** | Balance sheet accuracy | Accrued liability reports ($ value of untaken leave). |
| **HR Admin** | Compliance | Policy versioning & audit trails of manual adjustments. |
| **Legal/Compliance**| Statutory adherence | GDPR/Schrems II data residency & FMLA eligibility logs. |
| **Payroll** | Salary adjustment | "Negative Balance" deductions & "Final Settlement" exports. |

## 4. The Core Policy Engine (Functional Requirements)
The system must be built as a **Rules Engine**, not a static database.
*   **Entity-Based Sharding:** Policies are bound to `Legal_Entity` and `Country_ISO`.
*   **Multi-Unit Support:** Support for balances in "Days" (Standard), "Hours" (Industrial/EU), and "Units" (Comp-off).
*   **Temporal Logic:** Support for overlapping leave types (e.g., Sick Leave interrupting Annual Leave) with automatic re-calculation.
*   **Accrual Frequency:** Configurable accrual triggers (Daily, Monthly, Per-Pay-Period, or Annual Lump Sum).

## 5. Critical Operational Flows
### 5.1 Request & Approval (The State Machine)
*   **SLA & Escalation:** Mandatory 48-hour response window for Managers. Auto-escalation to the "Skip-Level" manager at T+72h. Optional "Auto-Approve" for low-impact requests (< 2 days).
*   **Delegation:** Managers can delegate approval authority to a "Proxy" for specific dates (Proxy must have equal or higher "Grade" in the hierarchy).

### 5.2 Capacity Guarding (Minimum Staffing)
*   The system must block approval if the request takes the "Departmental Availability" below a configurable threshold (e.g., 70% of the team must be present).

### 5.3 Leave Recall & Cancellation
*   **Post-Approval Cancellation:** Employees can request cancellation; if the leave date has passed, it requires HR approval to "Restore" the balance (Audit required).
*   **Recall:** Managers can "Recall" an employee from leave, triggering a workflow to restore prorated balance and notify Payroll of the status change.

### 5.4 Return-to-Work (RTW)
*   For Sick/Medical leave > 3 days, the system triggers a "Document Upload" task for medical clearance before the employee can resume work in the system.

## 6. Edge Case & Logic Resolution
*   **Overlapping Requests:** Hard-block on identical dates. Conflict resolution workflow for "Interruption" (e.g., converting vacation to sick leave).
*   **Insufficient Balance:** 
    *   **Annual Leave:** Hard-block if Balance < Request.
    *   **Statutory Leave (Sick/Parental):** Allow negative balance up to policy-defined "Debt Limit."
*   **Mid-Year Resignation:** Automated pro-rata truncation. Balance calculated based on "Worked Days / Total Year Days."
*   **Carry-Forward:** "Use It or Lose It" rules applied at Fiscal Year start. Support for "Grace Periods" (e.g., carry-over expires after 90 days).

## 7. Non-Functional Requirements (NFRs)
*   **Availability:** 99.95% uptime. Zero downtime during policy updates (hot-reloading of rules).
*   **Performance:** 
    *   Employee Dashboard load: < 500ms.
    *   Batch Accrual Process (50k users): < 30 minutes.
*   **Security:** OIDC/SAML integration. AES-256 encryption for "Leave Reason" (Sensitive Personal Data).
*   **Mobile:** Responsive web interface optimized for enterprise MDM (Mobile Device Management) browsers.

## 8. Integration & Data Strategy
*   **Identity (Inbound):** Daily sync with HRIS (Workday/SAP) for Org-Chart and Employee Status changes.
*   **Payroll (Outbound):** "Immutable Delta" export. Only send changes (credits/debits) since the last payroll cycle.
*   **Public Holidays (Global):** Integration with a "Global Calendar API" to automatically exclude weekends and regional holidays from leave duration math.

## 9. Assumptions & Constraints
*   **Assumption:** The HRIS is the "Master" for Employee Grade and Salary (used for liability calc).
*   **Constraint:** Data for EU employees must reside in EU data centers (AWS/Azure Regions).
*   **Out of Scope:** Time-tracking/Timesheets (ELMS is for "Exception Tracking" only).

---
**Version 1.0 Approved for Domain Modeling.**
