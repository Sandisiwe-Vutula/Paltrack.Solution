# Paltrack Solution

A full-stack app built with **.NET 8 API** and **Angular**, featuring clean architecture, JWT authentication, RabbitMQ messaging, and DevExtreme DataGrid integration.

---

## 🚀 Features

### Backend (.NET API)
- Clean Architecture
- JWT Auth + Refresh Tokens
- EF Core + SQL Server
- RabbitMQ Messaging
- Repository & Unit of Work
- Swagger (OpenAPI)
- DevExtreme Grid
- API Versioning

### Frontend (Angular)
- DevExtreme DataGrid
- JWT Auth + Route Guards
- Reactive Forms + Validation
- RxJS State Management
- Responsive SCSS Design

### Security
- JWT Token Storage
- Strong Password Validation
- CORS Configured
- Protected Endpoint

---

## Prerequisites

Install the following:

- [.NET 8 SDK](https://dotnet.microsoft.com/)
- [Node.js 18+](https://nodejs.org/)
- SQL Server
- RabbitMQ Server
- Git
- VS Code or Visual Studio 2022

---

## Setup Instructions

### 1. Clone the Repository

```bash
git clone https://github.com/Sandisiwe-Vutula/Paltrack.Solution.git
cd Paltrack.Solution
```

### 2. Backend Setup

```bash
cd src/Paltrack.Api
dotnet restore
dotnet run
```

> API runs at: `https://localhost:44380/`

### 3. Frontend Setup

```bash
cd paltrack-frontend
npm install
ng serve
```

> Angular app runs at: `http://localhost:4200`

---

##  Login

Use these credentials to test:

- **Email**: `admin@paltrack.com`
- **Password**: `Admin2025!`

> Password must include: uppercase, lowercase, number, special character, and be at least 6 characters long.
