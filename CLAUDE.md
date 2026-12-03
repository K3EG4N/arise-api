# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

.NET 10 solution (`arise-api.sln`), SQL Server via EF Core. There is no test project yet.

```bash
dotnet build arise-api.sln
dotnet run --project Arise.Api                # http://localhost:5153 (https: 7154); OpenAPI at /openapi/v1.json in Development

# EF Core migrations: DbContext lives in Infrastructure, startup/config in Api
dotnet ef migrations add <Name> --project Arise.Infrastructure --startup-project Arise.Api
dotnet ef database update --project Arise.Infrastructure --startup-project Arise.Api
```

Configuration (`ConnectionStrings:DefaultConnection`, `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`) is read from `Arise.Api/appsettings.Development.json`. CORS allows only `http://localhost:5173` (the frontend).

The root-level `Program.cs` is a leftover from the pre-clean-architecture version (`arise_api.*` namespaces). It belongs to no project and is not compiled. Ignore it; the real entry point is `Arise.Api/Program.cs`.

## Architecture

The solution uses clean architecture with CQRS through MediatR. Dependencies point inward:

- **Arise.Domain**: entities only. Most inherit from `BaseEntity` (`CreatedAt`, `UpdatedAt`, `DeletedAt`).
- **Arise.Application**: features, DTOs, the `Result` type, and interfaces (`IRepository<T>`, `IUnitOfWork`, `ITokenGenerator`, `IPasswordHasher`, `ICurrentUserService`). `AddApplication()` registers MediatR handlers and FluentValidation validators from this assembly.
- **Arise.Infrastructure**: `AriseDbContext`, the `IEntityTypeConfiguration` classes in `Persistence/Configuration` (applied by assembly scan), repositories, `UnitOfWork`, JWT and BCrypt. Everything is registered in `DependencyInjection.AddInfrastructure()`.
- **Arise.Api**: thin controllers. `CurrentUserService` (reads claims from `HttpContext`) lives here.

### Adding a feature

1. Under `Arise.Application/Features/<Entity>/`, create a folder per use case containing the `XCommand`/`XQuery` (an `IRequest<Result>` or `IRequest<Result<T>>`), its `XCommandHandler`, and an `XResponse` class when it returns data. Folder naming is inconsistent: newer features use `Command/` and `Query/`, older ones use `Commands/` and `Queries/`. Follow whatever the entity already uses.
2. Add an optional `AbstractValidator<T>` next to the command. It runs automatically through `AddFluentValidationAutoValidation` (model binding), not through a MediatR pipeline behavior.
3. In the controller (`[Authorize]`, `[Route("api/[controller]")]`, inject only `IMediator`), call `_mediator.Send(request, ct)` and return `result.ToActionResult()`.

### Conventions that span files

- **Result pattern**: handlers never throw for business errors. They return `Result.Failure(msg, ErrorType.X)`, and `Arise.Api/Extensions/ResultExtension.cs` maps `ErrorType` to HTTP status (Validation→400, Conflict→409, NotFound→404, Unauthorized→401, otherwise 500). Successful responses serialize the whole `Result` object (`isSuccess`, `message`, `value`, ...), not just the value.
- **User-facing messages are in Spanish** (e.g. `"Área creada correctamente."`).
- **Data access**: use the generic `IRepository<T>` (predicate-based `GetAllAsync`, `FirstOrDefaultAsync`, `AnyAsync`, `CountAsync` with `includes`). Create a specific repository (`IAreaRepository`, `IEmployeeRepository`, `ITeamRepository`) only for custom queries, and register it in `AddInfrastructure`. Repositories never save; call `IUnitOfWork.SaveChangesAsync(ct)` in the handler.
- **Soft delete**: deletes set `DeletedAt` (and `UpdatedAt`). There is no global query filter, so every query must include `x.DeletedAt == null` explicitly.
- **Audit timestamps**: `AriseDbContext.SaveChangesAsync` sets `CreatedAt` and `UpdatedAt` automatically for `BaseEntity`.
- **Sequential codes**: entities with business codes (e.g. Area `A001`) generate them in their repository (`GenerateNextCodeAsync`).
- **Pagination**: queries inherit `BaseFilter` (`Page`, `PageSize`, `Search`) and return `Result<PagedResult<T>>`. Existing handlers pass `request.Page` straight in as the **skip offset** and build the response with `PagedResult.FromSkipTake`. Keep this consistent with the frontend contract when adding paged endpoints.
- **Auth**: JWT bearer. Tokens carry `sub` = UserId and one `role` claim per role (`RoleClaimType = "role"`). Issuer and audience are not validated.
