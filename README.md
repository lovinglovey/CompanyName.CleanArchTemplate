# Clean Architecture Solution Template

> A production-ready .NET solution scaffolded with **Clean Architecture** + **DDD tactical patterns**.
> Layered, testable, dependency-inverted.

[![CI](https://img.shields.io/github/actions/workflow/status/lovinglovey/CompanyName.CleanArchTemplate/main/ci.yml?label=CI&style=flat-square)](https://github.com/lovinglovey/CompanyName.CleanArchTemplate/actions/workflows/ci.yml)
[![License](https://img.shields.io/github/license/lovinglovey/CompanyName.CleanArchTemplate?label=License&style=flat-square)](LICENSE)

---

## Why

Most enterprise .NET projects start from one of two places:

- `dotnet new webapi` and then a slow, tribal accumulation of layers — which ends up coupled
  in exactly the wrong places.
- A copy-pasted solution from three years ago, with dead abstractions nobody dares delete.

This template encodes the structure I actually want to start from: **dependencies point inward**,
the **domain has no framework dependencies**, and the seams are **already tested**.

---

## Install

```bash
dotnet new install CompanyName.CleanArchTemplate
```

Then create a solution:

```bash
dotnet new cleanarch -n Acme.Sales
cd Acme.Sales
dotnet test
```

Target framework can be chosen at generation time:

```bash
dotnet new cleanarch -n Acme.Sales --Framework net9.0
```

---

## What you get

```
Acme.Sales.slnx
├── src/
│   ├── Acme.Sales.Domain/          # no framework dependencies at all
│   │   ├── Common/
│   │   │   ├── Entity.cs           # identity-based equality
│   │   │   ├── AggregateRoot.cs    # consistency boundary + domain events
│   │   │   ├── ValueObject.cs      # structural equality
│   │   │   ├── DomainEvent.cs
│   │   │   ├── IRepository.cs      # owned by the domain, implemented outward
│   │   │   └── IUnitOfWork.cs
│   │   └── Orders/                 # a worked example aggregate
│   │       ├── Order.cs            # state machine + invariants
│   │       ├── OrderLine.cs
│   │       ├── Money.cs            # value object, currency-safe
│   │       ├── OrderStatus.cs
│   │       └── OrderEvents.cs
│   │
│   ├── Acme.Sales.Application/     # use cases, no infrastructure concerns
│   │   ├── Common/
│   │   │   ├── Interfaces/         # ports (implemented by Infrastructure)
│   │   │   ├── Behaviors/
│   │   │   └── Exceptions/         # ValidationException, NotFoundException
│   │   ├── Orders/CreateOrder/     # Command / Validator / Handler / Result
│   │   └── DependencyInjection.cs
│   │
│   ├── Acme.Sales.Infrastructure/  # EF Core, repositories, composition root
│   │   ├── Persistence/
│   │   │   ├── AppDbContext.cs
│   │   │   ├── AppUnitOfWork.cs
│   │   │   └── Repositories/
│   │   └── DependencyInjection.cs
│   │
│   └── Acme.Sales.Api/              # thin HTTP layer, minimal API + Swagger
│       ├── Endpoints/
│       ├── Program.cs
│       └── appsettings.json
│
└── tests/
    └── Acme.Sales.Tests/           # 14 passing tests out of the box
```

---

## Design decisions worth knowing

### The domain has zero framework dependencies

`Acme.Sales.Domain` references only `Microsoft.Extensions.Logging.Abstractions`. Not EF Core,
not ASP.NET, not a validation library. That means your business rules can be unit-tested in
milliseconds and the domain will never be dragged into a framework upgrade.

### Repositories are declared in the domain, implemented in Infrastructure

`IRepository<TAggregate, TId>` lives in `Domain/Common`. `Infrastructure` implements it.
The dependency arrow points inward, and the Application layer only ever sees the abstraction.

### Invariants live on the aggregate, not in the handler

`Order` owns its state machine:

```csharp
var order = Order.Create(customerId, lines);
order.Confirm();   // throws unless Draft and non-empty
order.Ship();      // throws unless Confirmed
order.Deliver();   // throws unless Shipped
order.Cancel();    // throws once Delivered or Cancelled
```

No handler can put an order into an illegal state, because the only way to change state is
through these methods.

### Money is a value object

```csharp
Money.Create(10.50m, "USD").Add(Money.Create(1m, "CNY")); // throws InvalidOperationException
```

Currencies never silently mix, and `Money` compares structurally — `10 USD == 10 USD`.

### Domain events are part of the aggregate

`Order` raises `OrderCreated` / `OrderConfirmed` / `OrderShipped` / `OrderDelivered` /
`OrderCancelled`. Wire them to your dispatcher in `Infrastructure` without touching the domain.

### Validation is dependency-free

`CreateOrderValidator` returns a `Dictionary<string, string[]>` rather than pulling in
FluentValidation. The Application layer stays dependency-light and you can swap the validation
approach later without refactoring the layer.

---

## Adapting it

The example `Order` aggregate exists to demonstrate the structure — replace it with your own
domain. Keep these four things:

1. Domain entities enforce their own invariants
2. Application layer contains use cases, no infrastructure types
3. Infrastructure implements the interfaces the domain declares
4. API layer stays thin — map a request, call a handler, map a response

Swap SQL Server for PostgreSQL by changing one line in `AddInfrastructure`. Swap the InMemory
provider for tests by calling `AddInMemoryDatabase()` instead.

---

## Verifying the template

The CI workflow does exactly what a consumer would do: install the template, generate a
solution, build it, and run the tests. If the template ever produces a broken solution, CI goes red.

```bash
dotnet new install . --force
dotnet new cleanarch -n Acme.Sales
cd Acme.Sales && dotnet test
```

---

## License

[MIT](LICENSE) © 2026 齐天大圣

---

<div align="center">

如果这个模板帮到了你，欢迎给个 ⭐ Star —— 这会让我继续完善它。

**Author** · [齐天大圣](https://github.com/lovinglovey) · C# / .NET 后端工程师

</div>
