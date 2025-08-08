**IMT Inventory Manager**

A comprehensive desktop application for managing and tracking IT inventory using barcode scanning technology.
**Features**
Automated asset tracking via barcode scanner
Real-time inventory management
Asset checkout/checkin system
Detailed analytics and reporting
Role-based access control
Barcode scanner integration
**Tech Stack**
C# / .NET Framework
Windows Forms
Entity Framework Core
SQL Server
MSTest for unit testing
**Prerequisites**
Visual Studio 2022
.NET Framework 4.8 or higher
SQL Server 2019 or higher
Compatible barcode scanner
**Installation**
Clone the repository

_git clone_ 

Open the solution in Visual Studio

_cd ITAssetManagement
start ITAssetManagement.sln_


Update database connection string in App.config
Run database migrations

_Update-Database_


**Development**
**Branch Strategy**
main: Production code
develop: Development integration
Feature branches: feature/[component]-[description]
Bug fixes: fix/[issue-description]

**Contributing**
Create feature branch from develop
Implement changes
Write/update tests
Create pull request
Await code review
Merge after approval

**Team**
Farhad: Database & Scanner Integration
Mohamed: UI/UX Design
Amgad: Reporting & Analytics
Testing

_dotnet test_

**License**
This project is licensed under the MIT License - see the LICENSE file for details.
Contact
For any queries, please reach out to the development team:
Team meetings: Every Saturday at 11:00 AM (Online)
Project management: GitLab Issues

Note: This is a student project developed at HTW Berlin
