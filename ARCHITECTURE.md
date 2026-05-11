# XYF Restaurant OS Desktop Product Foundation

XYF is structured as a WPF/.NET 8 desktop restaurant operating system with local PostgreSQL persistence, EF Core migrations, service-layer workflows and SaaS-ready extension points.

## Layers

- `Views`, `Components`, `Themes`, `Resources`: WPF XAML, reusable UI controls, visual tokens and desktop shell.
- `ViewModels`: MVVM state and commands. ViewModels depend on interfaces, not concrete infrastructure.
- `DTOs`: API-ready data contracts for auth, menu and order flows.
- `Models`: persisted restaurant ERP/POS domain models.
- `Interfaces`: service, repository, navigation, realtime, session, audit and validation contracts.
- `Data`: EF Core `RestaurantDbContext`, PostgreSQL bootstrapper, migrations, design-time factory and seed data.
- `Services`: application service implementations, PostgreSQL-backed operations and enterprise-readiness catalogs.
- `Repositories`: EF Core repository and unit-of-work implementations.
- `Authentication`: session, permissions, role access and route guard structures.
- `Navigation`: role-based routing and ViewModel resolution through DI.
- `Realtime`: SignalR-ready background event source and event aggregator.
- `Notifications`: notification center fed by realtime-style operational events.
- `State`, `Validation`, `Helpers`: client state, validation and MVVM primitives.

## Product Capabilities

- PostgreSQL database schema for restaurants, branches, users, roles, employees, tables, orders, order items, menu categories, menu items, recipes, ingredients, inventory, stock movements, bills, transactions, notifications and audit logs.
- First-run database bootstrap with realistic demo data for live restaurant and investor walkthroughs.
- Role-based authentication with persisted users, hashed passwords, remembered sessions and guarded navigation.
- Persistent waiter, kitchen, cashier, menu, recipe, inventory, billing, PDF export, table, notification and audit workflows.
- Offline-first placeholders for sync queue and connection state, with a safe demo cache if PostgreSQL is temporarily unavailable.
- Future adapters for SignalR realtime, QR ordering, Flutter tablet apps, owner mobile app, cloud sync, SaaS subscriptions, delivery integrations and AI analytics.
