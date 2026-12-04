# Strict Onion data access

We use one project per layer and keep EF Core out of Application and Domain. Application
defines repository interfaces plus `IUnitOfWork`; Infrastructure implements them against
`AppDbContext`. Read methods call `.AsNoTracking()` explicitly. This keeps the dependency rule
enforceable and lets handlers be tested without a database, at the cost of an extra interface
per aggregate.

**Considered Options**: Exposing `IApplicationDbContext` with `DbSet<T>` from Application (the
common Clean Architecture template) was rejected because it pulls EF Core into the Application
layer, which defeats the boundary this assignment is grading.
