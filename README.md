# SOHATS - Health Center Patient Management System
SOHATS is a comprehensive desktop application developed in C# designed to manage the daily operations of a local health center. The system provides a centralized platform for patient registration, clinical documentation, and administrative reporting, integrated with an MS SQL Server backend.

### System Architecture
The application is built on a modular architecture to ensure a clear separation between the user interface and database logic.
Database Layer: Managed by a centralized SQLHelper.cs to ensure secure and efficient data transactions.
Business Logic: Implemented across various specialized modules to handle specific healthcare workflows.

### Key Modules and Functionalities
Patient Management (HastaBilgileri.cs, HastaIslemleri.cs): Comprehensive tracking of patient demographics and medical history.
Clinic Configuration (PoliklinikTanitma.cs): Interface for defining and managing medical departments within the facility.
User Authentication and Authorization (Login.cs, KullaniciTanitma.cs): Secure access control for healthcare staff with specific role permissions.
Discharge and Billing (Taburcu.cs): Managing the finalization of patient visits and processing administrative closures.
Reporting System (Raporlar.cs): Generating data-driven insights and logs for clinical activities.
Utility Tools (DosyaBul.cs): Advanced search functionality to locate specific records within the system efficiently.

### Technical Stack
Language: C# (.NET Framework)
Interface: Windows Forms (WinForms)
Database: MS SQL Server
Data Access: ADO.NET with a custom SQL helper class.

### Setup and Database Integration
To run the project locally:
Restore the database using the provided SOHATS_Veritabani.sql file in MS SQL Server.
Update the connectionString in SQLHelper.cs to match your local server environment.
Build and run the solution using Visual Studio.
Update the connectionString in SQLHelper.cs to match your local server environment.

Build and run the solution using Visual Studio.
