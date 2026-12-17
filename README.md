# Westbridge Payroll Management System

A Windows desktop payroll management application built with **C#**, **.NET 10 Windows Forms**, and **Guna.UI2.WinForms**. Employee and attendance records are loaded from the PHP/Firestore payroll API; payroll calculations remain in the desktop app.

## Overview

Westbridge Payroll Management System is intended to organize employee information, attendance records, and payroll computations in one desktop application.

The current source includes:
- An employee form for adding and editing employee details.
- Employee information such as name, position, department, daily rate, birthday, and date hired.
- Employee account username and password-hash storage.
- Upload fields for an employee photo, resume, and PSA document.
- PHP API repositories for employee and attendance data.
- Attendance calculations based on completed Time In and Time Out records from the API.
- Payroll calculations, deductions, and text-based payslip formatting.

## Technology Stack

- **Language:** C#
- **Framework:** .NET 10 (Windows)
- **UI:** Windows Forms
- **UI Library:** Guna.UI2.WinForms 2.0.5.1
- **Backend:** PHP JSON API backed by Firebase Firestore
- **API transport:** HTTPS JSON over `HttpClient`
- **IDE:** Visual Studio (recommended)

## Project Structure

```text
payrollfinals/
├── BusinessLogic/
│   ├── AttendanceCalculator.cs
│   ├── GovernmentDeductions.cs
│   ├── PasswordHasher.cs
│   ├── PayrollCalculator.cs
│   ├── PayslipFormatter.cs
│   └── TimeClockService.cs
├── Data/
│   ├── PayrollApiClient.cs
│   ├── EmployeeRepository.cs
│   └── Database.cs
├── Forms/
│   ├── AddEmployeeForm.cs
│   ├── AttendancePage.cs
│   ├── DashboardPage.cs
│   ├── Form1.cs
│   ├── MainForm.cs
│   ├── PayrollPage.cs
│   ├── PayslipForm.cs
│   └── ResetPasswordForm.cs
├── Models/
│   ├── AttendanceRecord.cs
│   ├── AttendanceSummary.cs
│   ├── Employee.cs
│   ├── PayrollInput.cs
│   ├── PayrollResult.cs
│   └── PayrollSettings.cs
├── Program.cs
├── payrollfinals.csproj
└── payrollfinals.slnx
```

## Payroll Rules in the Current Code

The current payroll settings define:

| Item | Rule |
|---|---|
| Standard workdays | 22 days per month |
| Regular working hours | 8 hours per day |
| Hourly rate | Daily rate ÷ 8 |
| Overtime rate | Hourly rate × 1.25 |
| Absence deduction | Daily rate × number of absences |

The payroll calculator also computes SSS, PhilHealth, Pag-IBIG, and withholding tax using the formulas currently implemented in `BusinessLogic/GovernmentDeductions.cs`.

**Important:** These are the formulas currently present in this project's source code. Verify all payroll and statutory deduction rules against current official requirements before using the application for actual payroll processing.

## PHP API configuration

The desktop administrator login is intentionally hardcoded for prototyping and practicality during development. It is separate from the PHP API administrator account described below and is not suitable for production authentication. Replace it with a secure authentication system before deploying the app for real use.

For API access, set these Windows environment variables for the account running the app:

- `PAYROLL_API_BASE_URL`: API base URL, for example `https://your-service.onrender.com` (HTTPS required except for localhost).
- `PAYROLL_API_USERNAME` and `PAYROLL_API_PASSWORD`: a Firestore API administrator account. These are separate from the temporary desktop login and must match `/admin_accounts/admin` in Firestore.

For local development, store the values with .NET User Secrets instead of source code:

```powershell
dotnet user-secrets set PAYROLL_API_BASE_URL "http://127.0.0.1:8080/" --project payrollfinals.csproj
dotnet user-secrets set PAYROLL_API_USERNAME "<administrator-username>" --project payrollfinals.csproj
dotnet user-secrets set PAYROLL_API_PASSWORD "<administrator-password>" --project payrollfinals.csproj
```

Windows process environment variables take precedence over User Secrets. For deployed builds, set the three variables in the Windows environment or hosting configuration instead.

The app sends employee CRUD and attendance reads to the PHP API. `TimeClockService` is wired for API time-in/time-out calls, but `payrollfinals` currently has no employee punch screen; the separate TIOWestbridge app is the active time-clock client. Payroll is calculated in this desktop app from API employee and attendance data; statutory deductions are not submitted to the API. Employee documents remain local to each Windows computer because the API does not provide file upload/download endpoints. Keep credentials out of source control and use HTTPS for hosted APIs.

## Getting Started

### Requirements

- Windows
- Visual Studio with the **.NET desktop development** workload
- .NET 10 SDK
- NuGet package restore capability

### Run the project

1. Clone or download this repository.
2. Open `payrollfinals.slnx` in Visual Studio.
3. Allow NuGet packages to restore.
4. Set `payrollfinals` as the startup project if needed.
5. Build and run the project.

## Security and Privacy

- Do not commit real employee information, passwords, password exports, resumes, PSA documents, photos, or database files containing personal data.
- Do not upload `bin/`, `obj/`, `.vs/`, or local database files to a public repository.
- The application stores a password hash rather than the original password in the employee record. Keep employee documents and database backups private and protected.
- Use fictional sample data when demonstrating the application publicly.

## Current Limitations / Future Work

The following items should be completed and tested before the system is considered production-ready:

- Complete and test the employee Time In / Time Out workflow in the payroll application.
- Add secure shared storage for employee documents if they must be available on multiple computers.
- Review and validate statutory deduction formulas.
- Add automated tests for attendance and payroll calculations.
- Add proper access control and secure handling of employee documents.
- Validate the PHP API integration against the hosted service and Firestore account configuration.

## License

No license has been added yet. Until a license is selected, all rights remain with the project owner; others should not assume they have permission to reuse or redistribute the code.

## Development Status

Dashboard development is in progress.