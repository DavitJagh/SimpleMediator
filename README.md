# Simple Mediator Project

Welcome to the **Simple Mediator Project**! This repository demonstrates a clean architecture approach to building a robust .NET 10 Web API using the CQRS (Command Query Responsibility Segregation) pattern, Mediator pattern, and the Result Object pattern for state and error handling.

## 🚀 Features

- **.NET 10 Web API**: Built on the latest .NET framework.
- **CQRS Architecture**: Complete separation of read and write operations. Commands and Queries are neatly organized within the Application layer.
- **Result Object Pattern**: Uses `Result` and `Result<T>` to manage operation states and prevent expensive exception-throwing for validation or logic flow control.
- **Primary Constructors**: Leverages modern C# primary constructors for clean and concise dependency injection in classes and handlers.

## 📁 Project Structure

The solution follows a standard Clean Architecture layout:

- **`SimpleMediator.API`**: The entry point. Contains ASP.NET Core controllers (`ProductsController`), API configuration, and dependency wire-ups.
- **`SimpleMediator.Application`**: The core business logic and CQRS components.
  - Organized by operation folder (e.g., `Products/Commands/CreateProduct/`).
  - Contains Commands/Queries, Handlers, and Validators.
- **`SimpleMediator.Domain`**: Core domain models (`Product`), Data Transfer Objects (`ProductDto`), repository abstractions (`IProductRepository`), and the `Result`/`Result<T>` pattern definitions.
- **`SimpleMediator.Infrastructure.DataAccess`**: Data access implementation (`ProductRepository`), database entities, and context.

## 📋 Architectural Guidelines (Copilot Instructions)

If you are contributing to this project, please adhere to the following rules:
1. **CQRS Grouping**: Group CQRS operations by folder (e.g., `Products/Commands/CreateProduct/`). Each operation folder must contain its Command/Query, Handler, and Validator (if applicable).
2. **Primary Constructors**: Always use C# primary constructors for classes and handlers to ensure clean dependency injection.
3. **Result Object Pattern**: Use `Result<T>` or `Result` for returning states and data across the application layers instead of throwing exceptions for control flow.

## 💻 Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio 2026 (or your preferred IDE)

### Running the Project

1. **Clone the repository:**
   ```bash
   git clone https://github.com/your-username/SimpleMediatorProject.git
   cd SimpleMediatorProject
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Build the solution:**
   ```bash
   dotnet build
   ```

4. **Run the API:**
   ```bash
   cd SimpleMediator.Api
   dotnet run
   ```
   *Note: The API should start on a local dev server (e.g., `https://localhost:5001`). You can use Swagger/OpenAPI UI (if configured) to test the endpoints interactively.*

## 🛣️ API Endpoints

The `ProductsController` provides the following operations:
- **`GET /api/products`** - Get a list of all products.
- **`GET /api/products/{id}`** - Get a specific product by its ID.
- **`POST /api/products`** - Create a new product.
- **`PUT /api/products/{id}`** - Update an existing product.
- **`DELETE /api/products/{id}`** - Delete a product.

## 🤝 Contributing

Contributions, issues, and feature requests are welcome! Feel free to check out the [issues page](https://github.com/your-username/SimpleMediatorProject/issues).

## 📝 License

Distributed under the MIT License. See `LICENSE` for more information.
