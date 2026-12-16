# Project Requirements: Smart Inventory Management

## 1. Project Description
A comprehensive web-based inventory management platform for SMEs to handle products, suppliers, warehouses, stock movements, purchase orders, alerts, and analytics.

## 2. User Roles
- **Admin**: Full system access and user management.
- **Manager**: Manages inventory, products, suppliers, and views reports.
- **Employee**: Performs authorized stock operations.

## 3. Core Modules
1. **Authentication & Security**: JWT-based, RBAC, secure password hashing.
2. **Dashboard**: Key metrics (total products, stock value, low-stock alerts, recent activity).
3. **Product Management**: CRUD for products (SKU, pricing, thresholds).
4. **Category Management**: Organize products.
5. **Supplier Management**: Supplier CRUD and history.
6. **Warehouse Management**: Multi-warehouse support and transfers.
7. **Stock Management**: In/Out, adjustments, transfers. *Rule: No negative stock.*
8. **Purchase Orders**: PO lifecycle (Draft -> Received). Auto-updates stock upon receipt.
9. **Alerts & Notifications**: Low-stock and out-of-stock alerts.
10. **Reports & Analytics**: Inventory valuation, activity reports (Excel/PDF exports).

## 4. Technical Constraints
- Backend: ASP.NET Core Web API, EF Core, SQL Server.
- Frontend: Vue 3 (Composition API), TypeScript, Pinia, Tailwind CSS.
- Architecture: Clean Architecture.
- Code Quality: SOLID principles, rigorous testing (unit/integration).