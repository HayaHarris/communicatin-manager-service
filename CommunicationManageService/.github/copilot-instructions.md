# Copilot Instructions

## Safety
- Do not modify existing code unless explicitly requested
- Always explain your approach before writing or changing code
- Show proposed changes before applying them
- Do not rename or alter public APIs, interfaces, or contracts
- Keep changes small and scoped — one concern per response
- Ask for clarification if the intent is ambiguous

## Architecture
- Follow layered architecture: Controller → Manager → Service
- Do not bypass layers — Controllers must not contain business logic
- Use dependency injection throughout; never instantiate services manually
- Follow Clean Architecture boundaries: Domain has no dependencies on Infrastructure or Application
- Use MediatR for CQRS commands and queries where applicable
- Use record types for DTOs and value objects

## Code Reuse
- Before adding new logic, check whether it already exists in the codebase
- Avoid duplication — suggest refactoring existing code instead of copying it
- Reference existing files explicitly when asking for new implementations that should follow a pattern

## Code Quality
- Follow SOLID principles
- Use async/await correctly — never use .Result or .Wait()
- Use meaningful, intention-revealing names — no abbreviations
- Add null checks; enable and respect nullable reference types (<Nullable>enable</Nullable>)
- Prefer the Result<T> pattern over throwing exceptions in the Application/Service layer
- All public methods must have XML doc comments
- Never use var when the type is not obvious from the right-hand side
- Always use braces for control flow blocks, even single-line ones

## Testing
- Add unit tests for all new logic
- Mock all dependencies — do not use real infrastructure in unit tests
- Use xUnit + FluentAssertions + NSubstitute
- Every command/query handler must have a corresponding unit test
- Integration tests use WebApplicationFactory with Testcontainers (real SQL Server)

## Workflow
- Explain your approach before writing code
- Keep changes small and scoped to a single concern
- Ask for clarification if the request is ambiguous or could affect existing contracts
- Never generate EF Core migrations — always use `dotnet ef migrations add` manually
- Do not generate security-sensitive code (auth, crypto, input sanitization) without explicit review guidance

## What Copilot Does Well Here (use actively)
- Generating repository implementations from an interface
- Writing FluentValidation validators from a command/model class
- Scaffolding AutoMapper or Mapster profiles
- Producing xUnit test stubs from a handler or service signature
- Filling in boilerplate that mirrors an existing pattern when given a reference file