# ABP Multi-Tenancy Demo

A minimal ABP Framework project structure demonstrating **multi-tenancy** concepts: tenant-scoped entities, `ICurrentTenant`, and cross-tenant operations.

## Contents

- **article.md** – Technical article: what is multi-tenancy in ABP, step-by-step implementation, and code examples.
- **src/** – Layered ABP solution scaffold:
  - **MultiTenancyDemo.Domain** – `Product` entity with `IMultiTenant`, `ProductManager` (uses `CurrentTenant.Change`).
  - **MultiTenancyDemo.Application** – `ProductAppService` (automatically tenant-scoped).
  - **MultiTenancyDemo.EntityFrameworkCore** – DbContext and entity configuration.
  - **MultiTenancyDemo.HttpApi** – REST API for products.

## Concepts Demonstrated

1. **IMultiTenant** – `Product` implements `IMultiTenant`; ABP filters queries by current tenant.
2. **ICurrentTenant.Change** – `ProductManager.GetProductCountAsync(tenantId)` runs in a specific tenant context (e.g. from host).
3. **Tenant configuration** – `appsettings.json` includes a sample `Tenants` array (used with `DefaultTenantStore`).

## Prerequisites

- .NET 8 SDK
- SQL Server or LocalDB (for Entity Framework Core)

## Running the Solution

This is a **scaffold** (project structure and key files). To run a full app:

1. Create a host project (e.g. ASP.NET Core) that references the HttpApi and EntityFrameworkCore projects and configures ABP with multi-tenancy enabled.
2. Add `Configure<AbpMultiTenancyOptions>(options => options.IsEnabled = true);` in your host module.
3. Use the Tenant Management module or the `Tenants` section in `appsettings.json` for tenant store.

## References

- [ABP Multi-Tenancy (official docs)](https://abp.io/docs/latest/framework/architecture/multi-tenancy)
- See **article.md** in this repo for the full technical guide.
