# System Architecture: Smart Inventory Management

## 1. Overview
The application follows **Clean Architecture** principles to ensure a decoupled, testable, and maintainable codebase.

## 2. Layers

### SmartInventory.Domain
- The core of the application.
- Contains entities, value objects, exceptions, and core domain interfaces.
- **Dependencies:** None.

### SmartInventory.Application
- Contains business use cases and logic.
- Defines interfaces for external services (e.g., persistence).
- Uses DTOs (Data Transfer Objects) and Mappings.
- **Dependencies:** Domain.

### SmartInventory.Infrastructure
- Implementation of persistence (EF Core, SQL Server).
- External service integrations (Email, File storage).
- Implementation of Identity and JWT token generation.
- **Dependencies:** Application, Domain.

### SmartInventory.API
- Entry point for HTTP requests.
- Controllers, Middlewares, and Dependency Injection configuration.
- **Dependencies:** Infrastructure, Application.

### smart-inventory-ui
- Vue.js 3 SPA (Single Page Application).
- Communicates with the API via REST.

## 3. Data Flow
1. User interacts with the **Vue.js Frontend**.
2. Frontend sends an HTTP request to **SmartInventory.API**.
3. API delegates the request to the **Application Layer** (Command/Query).
4. Application Layer processes business logic, interacting with the **Domain Layer**.
5. Application Layer uses the **Infrastructure Layer** (via interfaces) for persistence.
6. The result is returned through the layers back to the Frontend.

## 4. Security
- **Authentication:** JWT (JSON Web Tokens).
- **Authorization:** Role-Based Access Control (Admin, Manager, Employee).
- **Validation:** FluentValidation for request payloads.
- **Persistence:** SQL Server with secure connection management.
