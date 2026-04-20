# Copilot Instructions

## Project Guidelines
- Group CQRS operations by folder (e.g. Products/Commands/CreateProduct/, containing command, handler, and validator). Each operation folder contains the Command/Query and its Handler.
- Use primary constructors for classes and handlers.
- Use Result Object Pattern with states across the application (e.g., Result<T> / Result).