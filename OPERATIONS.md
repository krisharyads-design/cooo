# XYF Restaurant OS Operations Guide

## Local PostgreSQL

Default connection string:

```text
Host=localhost;Port=5432;Database=xyf_restaurantos;Username=postgres;Password=postgres
```

Override it in `appsettings.json` or with the standard `ConnectionStrings__RestaurantDb` environment variable.

Apply schema:

```powershell
dotnet tool restore
dotnet dotnet-ef database update
```

For deployment review or manual DBA execution, use:

```text
Data\Migrations\xyf_restaurantos_full.sql
```

On startup, XYF also calls EF Core migrations and seeds demo data when the database is empty.

## Seeded Demo Logins

Every seeded user uses password `11111`.

```text
owner / manager / cashier / waiter / kitchen / admin
```

## Live Demo Workflows

- Owner dashboard: revenue, live orders, table occupancy, staff, inventory alerts, branch comparison and notifications.
- Waiter panel: select table, build order, add item notes, hold/resume, repeat item and send to kitchen.
- Recipe deduction: recipe-linked items deduct mapped inventory automatically when sent to kitchen.
- Kitchen display: accept, prepare, mark ready and complete orders with persisted status updates.
- Cashier panel: generate PDF invoices, settle bills, record bill/payment/transaction data and free the table.
- Menu management: create categories, add/duplicate/delete items, toggle availability and keep changes in PostgreSQL.
- Inventory: add stock items, review recipe links, movement logs and low-stock warnings, export inventory PDF.
- Employees: add real staff profiles, assign roles and manage shift/attendance placeholders.

## Startup Safety

If PostgreSQL is offline, XYF logs the failure and runs from a demo cache so investor presentations do not crash. Once PostgreSQL is available, the same workflows use the real EF Core persistence layer.
