# Copilot Instructions

## Project Guidelines
- Group CQRS operations by separating them into Commands and Queries folders. Do not use subfolders per operation.
- Use primary constructors for classes and handlers.
- Use Result Object Pattern with states across the application (e.g., Result<T> / Result).

- Do not allow calling a handler from another handler. Handlers must only be invoked via Mediator. If you need shared logic between operations, use Domain Services or Repositories instead.
