# Inventory Management System – ASP.NET MVC & Web API

## Short Description

A multi-company inventory management system developed using **ASP.NET MVC 5, ASP.NET Web API, Entity Framework, SQL Server, jQuery AJAX, and Bootstrap**.

The system manages products, categories, suppliers, customers, purchases, sales, stock, invoices, users, roles, and role-based permissions.

---

## Features

* Multi-company architecture
* Authentication and session management
* Role-based access control
* Menu-level permissions
* View / Add / Edit / Delete permissions
* Category Management
* Product Management
* Supplier Management
* Customer Management
* Purchase Management
* Sales Management
* Stock Management
* Invoice Printing
* Purchase Reports
* Sales Reports
* Stock Reports
* Excel Export
* PDF Reports
* Dashboard
* AJAX-based operations
* Server-side authorization

---

## Module Wise Screenshots

### 1. Login

<img width="1366" height="768" alt="Login" src="https://github.com/user-attachments/assets/20967ebf-325d-4a51-a1b9-9b6fd5bd3f69" />

### 2. Dashboard

<img width="1363" height="636" alt="Dashboard" src="https://github.com/user-attachments/assets/fc5b1bf7-35ec-4e44-aa23-5ae8deb0c139" />

<img width="1362" height="635" alt="Dashboard" src="https://github.com/user-attachments/assets/91066aa5-2e32-4c9a-ad88-2c088aaa7707" />

<img width="1362" height="636" alt="Dashboard" src="https://github.com/user-attachments/assets/bd79b543-eac0-4f44-9417-fc23f738852e" />

<img width="1365" height="648" alt="Dashboard" src="https://github.com/user-attachments/assets/55950676-1bd0-4cd0-a840-61aa1c26ee94" />

<img width="1357" height="639" alt="Dashboard" src="https://github.com/user-attachments/assets/997235a5-639a-4e7b-a9b5-7451eddc49b9" />

### 3. Category Management

<img width="1360" height="632" alt="Category Management" src="https://github.com/user-attachments/assets/1877ab38-f0e1-4248-a9d2-390e48de9a75" />

### 4. Product Management

<img width="1363" height="636" alt="Product Management" src="https://github.com/user-attachments/assets/05d9e4f2-2640-476a-b1d7-d1f6454aeb1b" />

### 5. Supplier Management

<img width="1352" height="636" alt="Supplier Management" src="https://github.com/user-attachments/assets/f323fd90-63f3-49ab-bcd1-e67a24832892" />

### 6. Customer Management

<img width="1360" height="645" alt="Customer Management" src="https://github.com/user-attachments/assets/01643578-cedd-42f6-b3e1-844c2d98d25c" />

### 7. Purchase Entry

<img width="1362" height="647" alt="Purchase Entry" src="https://github.com/user-attachments/assets/976d8ca0-e432-4b82-b42d-3fac6756b15e" />

### 8. Sales Entry

<img width="1365" height="647" alt="Sales Entry" src="https://github.com/user-attachments/assets/c7ce58e6-78fb-46dc-82bc-761b1aeaa051" />

### 9. Sales List

<img width="1365" height="637" alt="Sales List" src="https://github.com/user-attachments/assets/29cfd367-dec8-4189-9f92-42dc04caa408" />

### 10. Reports

<img width="1360" height="647" alt="Reports" src="https://github.com/user-attachments/assets/444270a8-3270-49b8-b1cc-6543acc4adf5" />

### 11. User Management

<img width="1365" height="635" alt="User Management" src="https://github.com/user-attachments/assets/56d55376-4e67-4df1-8349-86577cd1f76c" />

### 12. Role Management

<img width="1365" height="638" alt="Role Management" src="https://github.com/user-attachments/assets/fa745e1e-4d82-4fd7-96f5-d30723efa432" />

### 13. Permission Management

> Role-based menu and CRUD permissions are implemented using server-side authorization.

### 14. Stock Report

<img width="1360" height="634" alt="Stock Report" src="https://github.com/user-attachments/assets/84f14893-ca77-4749-bed1-7628422361f4" />

### 15. Purchase Report

<img width="1364" height="638" alt="Purchase Report" src="https://github.com/user-attachments/assets/af1bcfeb-3312-43be-8796-fde14cc3a1b7" />

### 16. Sales Report

<img width="1361" height="637" alt="Sales Report" src="https://github.com/user-attachments/assets/7c6d81a7-7b88-4a2e-a700-31fa1542f2b9" />

### 17. Excel Export

<img width="1360" height="642" alt="Excel Export" src="https://github.com/user-attachments/assets/ef7b8a94-b9e8-4408-ab0d-de9a7a180ce9" />

<img width="1365" height="568" alt="Excel Export" src="https://github.com/user-attachments/assets/286f9edc-a2dd-4f46-be55-338e77bc9392" />

### 18. PDF Report

<img width="1353" height="649" alt="PDF Report" src="https://github.com/user-attachments/assets/5db455eb-c602-4777-a124-f5f20e8f3951" />

<img width="1342" height="641" alt="PDF Report" src="https://github.com/user-attachments/assets/22e6a7fb-b6a3-4d15-acec-e21572a46cbf" />

---

## Technology Stack

### Frontend

* ASP.NET MVC 5
* Razor
* Bootstrap
* jQuery
* AJAX
* JavaScript

### Backend

* ASP.NET Web API
* C#
* Entity Framework

### Database

* SQL Server

### Reporting

* ClosedXML
* Rotativa

### Security

* Session Authorization
* Role-Based Authorization
* Menu Permissions
* CRUD Permissions
* Anti-Forgery / CSRF Protection




---

## Project Architecture

The application follows a **two-layer web application architecture** consisting of an ASP.NET MVC frontend and a separate ASP.NET Web API backend.

```text
User
  │
  ▼
ASP.NET MVC 5
  │
  │ HTTP / JSON / AJAX
  ▼
ASP.NET Web API
  │
  ▼
Entity Framework
  │
  ▼
SQL Server
```

### Frontend – ASP.NET MVC 5

The MVC application is responsible for:

* User interface and Razor views
* Session management
* Authentication
* Client-side validation
* AJAX operations
* Calling Web API endpoints
* Role and permission-based UI visibility
* Invoice and report presentation
* Excel and PDF export

### Backend – ASP.NET Web API

The Web API application is responsible for:

* Business operations
* CRUD APIs
* Database communication
* Company-wise data filtering
* Purchase and sales processing
* Stock management
* Reporting APIs
* User and role management

### Database Layer

**SQL Server** is used as the primary database.

Entity Framework is used for database access and entity mapping.

---

## Modules

| Module                | Description                                         |
| --------------------- | --------------------------------------------------- |
| Dashboard             | Displays inventory and business summary information |
| Category Management   | Manage product categories                           |
| Product Management    | Manage products, prices and stock                   |
| Supplier Management   | Manage supplier information                         |
| Customer Management   | Manage customer information                         |
| Purchase Management   | Create and manage purchase entries                  |
| Sales Management      | Create and manage sales transactions                |
| Sales List            | View, edit and manage sales records                 |
| Invoice               | Generate and print sales invoices                   |
| User Management       | Create and manage application users                 |
| Role Management       | Manage application roles                            |
| Permission Management | Configure menu and CRUD permissions                 |
| Stock Report          | View current product stock                          |
| Purchase Report       | Filter and view purchase records                    |
| Sales Report          | Filter and view sales records                       |
| Excel Export          | Export reports to Excel                             |
| PDF Reports           | Generate printable PDF reports                      |

---

## Role & Permission System

The application implements **role-based access control** with company-specific role mapping.

Permissions are managed at both **menu level** and **CRUD action level**.

### Permission Types

* View
* Add
* Edit
* Delete

### Permission Flow

```text
Company
   │
   ▼
Company Role Mapping
   │
   ▼
Role
   │
   ▼
Menu Permission
   │
   ├── View
   ├── Add
   ├── Edit
   └── Delete
```

The system uses server-side authorization to prevent unauthorized operations.

Menu visibility is controlled according to the logged-in user's permissions, while actual Add, Edit and Delete operations are also validated on the server side.

---

## Multi-Company Architecture

The system is designed to support multiple companies.

Company-specific data is isolated using `CompanyId`.

The application maintains company context through the authenticated user's session and applies company-level filtering when retrieving business data.

```text
Company
   │
   ├── Users
   ├── Roles
   ├── Categories
   ├── Products
   ├── Suppliers
   ├── Customers
   ├── Purchases
   └── Sales
```

This architecture allows multiple companies to use the same application while keeping their operational data separated.

---

## Reporting

The system provides multiple reporting options:

### Stock Report

Displays:

* Product
* Category
* Current Stock
* Purchase Price
* Sale Price
* Stock Value

### Purchase Report

Supports:

* Date filtering
* Supplier filtering
* Purchase transaction listing
* Grand total

### Sales Report

Supports:

* Date filtering
* Customer filtering
* Sales transaction listing
* Grand total

### Export Options

Reports can be exported in:

* Excel format using **ClosedXML**
* PDF format using **Rotativa**

---

## Database

The application uses **Microsoft SQL Server** as the database.

Major database entities include:

* Company
* Users
* RolesMaster
* CompanyRolesMapping
* MenusMaster
* RoleMenuPermission
* Categories
* Products
* Suppliers
* Customers
* Purchases
* PurchaseDetails
* Sales
* SalesDetails

Entity Framework is used for database interaction and entity mapping.

---

## Security

Security features implemented in the application include:

* Authentication
* Session-based authorization
* Role-based authorization
* Company-level data isolation
* Menu-level permissions
* CRUD permissions
* Server-side permission validation
* Anti-Forgery / CSRF protection
* Session expiry handling
* Password validation
* Password hashing
* Restricted access to unauthorized modules

---

## Project Structure

The project is organized into separate frontend and backend applications.

```text
InventoryManagementSystem
│
├── InventoryManagementSystem
│   ├── Controllers
│   ├── Models
│   ├── ViewModels
│   ├── Views
│   ├── Filters
│   ├── Helpers
│   ├── Scripts
│   └── Content
│
├── InventoryManagementWebAPIService
│   ├── Controllers
│   ├── Models
│   ├── ViewModels
│   ├── DAL
│   └── Services
│
└── Database
    ├── Tables
    ├── Stored Procedures
    └── SQL Scripts
```

---

## Installation & Setup

### Prerequisites

Before running the project, install:

* Visual Studio
* .NET Framework compatible with the solution
* SQL Server
* SQL Server Management Studio
* IIS Express or IIS

### Database Setup

1. Create a database in SQL Server.
2. Execute the provided database scripts.
3. Create the required tables and relationships.
4. Configure the database connection string in the application configuration.
5. Configure the Web API URL in the MVC application's settings.

### Run the Application

1. Open the solution in Visual Studio.
2. Configure the MVC project as the startup project.
3. Make sure the Web API project is available.
4. Verify the SQL Server connection.
5. Verify the Web API URL.
6. Build the solution.
7. Run the application.

> **Note:** Do not commit passwords, connection-string credentials, encryption keys, API secrets, or other sensitive configuration values to GitHub.

---

## Application Flow

```text
Login
  │
  ▼
Authentication
  │
  ▼
Company & User Context
  │
  ▼
Role & Permission Validation
  │
  ▼
Dashboard
  │
  ├── Category
  ├── Product
  ├── Supplier
  ├── Customer
  ├── Purchase
  ├── Sales
  ├── Users
  ├── Roles
  └── Reports
```

---

## Future Enhancements

Possible future improvements include:

* Advanced dashboard analytics
* Low stock notifications
* Inventory valuation reports
* Supplier payment tracking
* Customer payment tracking
* Purchase and sales tax/GST reports
* Audit logging
* Email notifications
* API documentation using Swagger
* Automated testing
* Deployment using IIS or cloud hosting

---

## License

This project is created as a portfolio/business application demonstrating **ASP.NET MVC 5, ASP.NET Web API, Entity Framework, SQL Server, authentication, authorization, inventory management, and reporting**.
