# DecodeLabs Backend API - Industrial Training Project 2

## Project Overview
This project serves as the core backend engine developed during the Industrial Training phase at DecodeLabs (Batch 2026). The primary focus of Project 2 is to architect a robust, production-ready, and lightweight RESTful API that handles application logic and data processing without relying on traditional heavy database management servers. 

Adhering to strict enterprise-level software engineering standards, this system functions as the "brain" of the application, managing user operations, ensuring data integrity, and establishing a seamless communication standard through precise API design.

## Purpose & Core Objectives
The fundamental objectives of this project include:
- **Architectural Mastery:** Building a decoupled server-side engine focused entirely on data flows rather than user interface aesthetics.
- **RESTful Standardization:** Implementing strict HTTP methods (GET, POST, DELETE) aligned with pluralized noun-based resource paths (e.g., `/api/users`).
- **Data Integrity & Validation:** Ensuring all incoming payloads are server-validated to block corrupted, incomplete, or malformed data requests.
- **Persistent Local Data:** Moving beyond volatile in-memory arrays to a persistent, zero-configuration data engine utilizing SQLite for reliable local storage.

## System Architecture & Technical Stack
The backend is engineered using a modern, scalable Microsoft technology stack:
- **Framework:** ASP.NET Core Web API (.NET 8.0)
- **Database Engine:** SQLite (via `Microsoft.Data.Sqlite` library)
- **Data Interchange Format:** JSON (JavaScript Object Notation)
- **Testing Interface:** Postman Client

## How the Application Works

### 1. Database Layer (Zero-Configuration SQLite)
Upon application startup, the `UsersController` initializes a connection string pointing to a local file (`Data Source=decodelabs.db`). A constructor-level database script runs automatically using `CREATE TABLE IF NOT EXISTS Users`, making the application entirely self-contained and ready for deployment without external server installations.

### 2. Request-Response Pipeline
- **Data Injection Protection:** SQL queries are completely parameterized (e.g., using `$name`, `$email`) to guarantee defense against unauthorized SQL injection vulnerabilities.
- **Automatic Model Validation:** Utilizing Data Annotations (`[Required]`, `[EmailAddress]`), the API engine transparently checks user input at the HTTP boundary. If a constraint fails, it terminates the request instantly and responds with a standard `400 Bad Request`.

### 3. API Endpoints Specification

| HTTP Method | Resource Path | Expected Payload (JSON) | Success Status Code | Failure Status Code | Purpose |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **GET** | `/api/users` | *None* | `200 OK` | `500 Internal Error` | Fetches the complete list of registered users from SQLite. |
| **POST** | `/api/users` | `{ "name": "string", "email": "string" }` | `201 Created` | `400 Bad Request` | Validates data format and registers a new user into the database. |
| **DELETE** | `/api/users/{id}` | *URL Parameter* | `200 OK` | `404 Not Found` | Targets a specific record by ID and safely removes it from the storage layer. |

## Local Setup & Testing Instructions

### Prerequisites
- Visual Studio 2022 or .NET 8.0 SDK installed.
- Postman Desktop Agent/Client.

### Execution Steps
1. Clone or copy the project repository onto your local workstation.
2. Open the solution file (`.sln`) in Visual Studio.
3. Open the **Package Manager Console** (`Tools -> NuGet Package Manager`) and ensure the dependencies are restored via:
   ```powershell
   Install-Package Microsoft.Data.Sqlite