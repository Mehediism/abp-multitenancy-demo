# ABP Framework Multi-Tenancy: A Technical Guide

## What is Multi-Tenancy in ABP?

**Multi-tenancy** is a software architecture where a single instance of an application serves multiple customers (tenants). Each tenant is a group of users who share common access with specific privileges. ABP Framework provides built-in infrastructure so you can build SaaS applications with shared hardware and software while keeping tenant data isolated.

### Terminology: Host vs Tenant

- **Tenant** – A customer of the SaaS application (e.g. a company paying for the service).
- **Host** – The owner of the application who manages the system and tenants.

The Host has no `TenantId` (null); tenants have a non-null `TenantId`. Entities with `TenantId == null` belong to the host (e.g. host users in the Identity module).

### Why Multi-Tenancy?

- **Single deployment** – One codebase and one deployment serve all tenants.
- **Data isolation** – Tenants only see their own data; ABP applies filters automatically.
- **Flexible storage** – Single database, database-per-tenant, or hybrid.

---

## Step-by-Step Implementation

### 1. Enable Multi-Tenancy

Multi-tenancy is **disabled by default** in ABP but **enabled by default** in the startup template. Enable it explicitly in your module:

```csharp
Configure<AbpMultiTenancyOptions>(options =>
{
    options.IsEnabled = true;
});
```

Use a constant in your solution (e.g. `MultiTenancyConsts.IsEnabled`) so you can toggle it in one place.

### 2. Choose Database Architecture

ABP supports:

| Approach | Description |
|----------|-------------|
| **Single database** | All tenants in one database; tenant rows distinguished by `TenantId`. |
| **Database per tenant** | Each tenant has its own database (connection string per tenant). |
| **Hybrid** | Some tenants share a DB, others have dedicated DBs. |

For database-per-tenant in the open-source version, you need to implement tenant DB creation/migration yourself or use the SaaS (PRO) module.

### 3. Make Entities Multi-Tenant Aware

Implement `IMultiTenant` on entities that must be tenant-scoped:

```csharp
using System;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace MultiTenancyDemo.Products
{
    public class Product : AggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }  // From IMultiTenant

        public string Name { get; set; }
        public float Price { get; set; }
    }
}
```

- **Nullable `TenantId`** – `null` means the entity belongs to the **Host** (e.g. host users). Non-null means it belongs to that tenant.
- ABP sets `TenantId` automatically when creating entities (from `ICurrentTenant.Id`).
- Queries are automatically filtered by current tenant; you do not add `TenantId` conditions manually.

### 4. Use ICurrentTenant

`ICurrentTenant` is the main service for multi-tenancy:

- **Id** – Current tenant ID (null for host).
- **Name** – Current tenant name.
- **IsAvailable** – True when `Id` is not null.

It is already available as `CurrentTenant` in `ApplicationService`, `DomainService`, and `AbpController`. In other classes, inject `ICurrentTenant`.

**Operate on behalf of a specific tenant (e.g. from host):**

```csharp
using (CurrentTenant.Change(tenantId))
{
    return await _productRepository.GetCountAsync();
}
```

Use `CurrentTenant.Change(null)` to switch to the host context. Always use `Change` inside a `using` block.

### 5. Disable Multi-Tenancy Filter When Needed

To query across all tenants (e.g. admin report), temporarily disable the multi-tenancy data filter:

```csharp
using (_dataFilter.Disable<IMultiTenant>())
{
    return await _productRepository.GetCountAsync();
}
```

Inject `IDataFilter`. This does not work when tenants use separate databases; you would need to query each DB separately.

### 6. Determine the Current Tenant (Resolvers)

ABP resolves the current tenant via **Tenant Resolvers**. Default order:

1. **CurrentUserTenantResolveContributor** – From current user claims (should be first for security).
2. **QueryStringTenantResolveContributor** – e.g. `?__tenant=tenant1`.
3. **RouteTenantResolveContributor** – Route value `__tenant`.
4. **HeaderTenantResolveContributor** – Header `__tenant`.
5. **CookieTenantResolveContributor** – Cookie `__tenant`.

**Subdomain resolver example** (e.g. `tenant1.mydomain.com`):

```csharp
Configure<AbpTenantResolveOptions>(options =>
{
    options.AddDomainTenantResolver("{0}.mydomain.com");
});
```

The parameter name `__tenant` can be changed via `AbpAspNetCoreMultiTenancyOptions.TenantKey`.

### 7. Tenant Store

`ITenantStore` provides tenant configuration (e.g. id, name, connection strings). The **Tenant Management module** (included in the startup template) implements it with a database and UI. Without it, use `DefaultTenantStore` and configure tenants in `appsettings.json`:

```json
"Tenants": [
  {
    "Id": "446a5211-3d72-4339-9adc-845151f8ada0",
    "Name": "tenant1",
    "NormalizedName": "TENANT1"
  },
  {
    "Id": "25388015-ef1c-4355-9c18-f6b6ddbaf89d",
    "Name": "tenant2",
    "NormalizedName": "TENANT2",
    "ConnectionStrings": {
      "Default": "Server=...;Database=Tenant2Db;..."
    }
  }
]
```

### 8. Middleware

Multi-tenancy middleware sets the current tenant from the request. It is usually placed right after authentication:

```csharp
app.UseAuthentication();
app.UseMultiTenancy();
```

This is already configured in the ABP startup template.

---

## Code Examples Summary

### Entity (IMultiTenant)

```csharp
public class Product : AggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }
    public string Name { get; set; }
    public float Price { get; set; }
}
```

### Domain service: operate in tenant context

```csharp
public async Task<long> GetProductCountAsync(Guid? tenantId)
{
    using (CurrentTenant.Change(tenantId))
    {
        return await _productRepository.GetCountAsync();
    }
}
```

### Domain service: query all tenants (single DB)

```csharp
public async Task<long> GetTotalProductCountAsync()
{
    using (_dataFilter.Disable<IMultiTenant>())
    {
        return await _productRepository.GetCountAsync();
    }
}
```

### Custom tenant resolver (skeleton)

```csharp
public class MyCustomTenantResolveContributor : TenantResolveContributorBase
{
    public override string Name => "Custom";

    public override Task ResolveAsync(ITenantResolveContext context)
    {
        // Set context.TenantIdOrName if you can resolve the tenant
        return Task.CompletedTask;
    }
}
```

Register it:

```csharp
Configure<AbpTenantResolveOptions>(options =>
{
    options.TenantResolvers.Add(new MyCustomTenantResolveContributor());
});
```

---

## References

- [ABP Multi-Tenancy (official docs)](https://abp.io/docs/latest/framework/architecture/multi-tenancy)
- [Multi-Tenancy with Separate Databases in .NET and ABP Framework](https://community.abp.io) (community article)
- ABP Framework documentation – [Framework category](https://abp.io/docs/latest/framework/architecture/domain-driven-design)

---

*This article is based on the official ABP Framework documentation and is intended for developers implementing multi-tenancy in ABP applications.*
