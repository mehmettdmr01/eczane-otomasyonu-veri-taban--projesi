===========================================================
PHARMACY AUTOMATION SYSTEM - INSTALLATION AND USER GUIDE
===========================================================

1. PROJECT DESCRIPTION
This application is a comprehensive desktop automation system 
designed to manage pharmacy processes. It features role-based 
access for Doctors, Pharmacists, and Administrators. All 
database operations are optimized using Stored Procedures, 
Triggers, and Functions within Microsoft SQL Server.

2. SYSTEM REQUIREMENTS AND INSTALLATION
- Database Management: Microsoft SQL Server (Mandatory).
- Development Environment: Visual Studio.
- Database Setup: 
  * Execute the SQL script located in the 'Database' folder using 
    SSMS or attach the .mdf file.
  * Adjust the Connection String within the project (App.config) 
    to match your local server settings.

3. RUNNING THE PROJECT
- Choose your role from the 'Main Login' screen when you start the application.
- ADMIN PANEL: Perform user management (Add/Delete/List) via 'FormAdmin'.
  * Default Admin Credentials -> Username: "admin" | Password: "123"
- DOCTOR PANEL: Select a patient and prescribe medications via the 'Prescribe' tab.
  * Default Doctor Credentials -> Username: "doktor1" | Password: "1234"
- PHARMACIST PANEL: Search for prescriptions by Patient ID and complete sales.
  * Default Pharmacist Credentials -> Username: "eczaci1" | Password: "1234"

4. TECHNICAL FEATURES & LIVE DEMONSTRATION PLAN
Database integrity and business logic are managed directly on the 
SQL Server side. These features will be demonstrated as follows:

1. TRIGGERS (In-App Demonstration)
- trg_StockUpdate: Automatically decreases stock levels after a sale.
- trg_PreventZeroStock: Blocks sales if medication stock is insufficient.
- trg_AdminProtection: Prevents deletion of system administrator accounts.
- trg_PrescriptionLogger: Records every new prescription into a log table.

2. STORED PROCEDURES (Data Processing)
- Complex CRUD operations are handled via SPs: sp_AddPrescription, 
  sp_UpdateInventory, sp_CreateUser, etc.

3. VIEW AND FUNCTIONS (SQL Server / SSMS Demonstration)
- VIEW: 'vw_DetailedPrescriptions' - Joins tables for detailed analysis.
  (Query: SELECT * FROM vw_DetailedPrescriptions)
- FUNCTION: 'fn_GetStockStatus' - Returns "Critical" or "Sufficient" status.
  (Query: SELECT Name, dbo.fn_GetStockStatus(Stock) FROM Medicines)

4. INSTALLATION NOTE
- The .sql file generated via 'Generate Scripts' includes both the 
  schema and sample data for the presentation.

5. OTHER FILES
- 'Project Report.docx': Summary of purpose, tables, and database objects.
- 'ER Diagram': Schematic representation located in the database folder.

