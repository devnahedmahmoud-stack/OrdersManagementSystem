<img width="1660" height="621" alt="Screenshot 2026-12-16 212841" src="https://github.com/user-attachments/assets/b0f31757-c292-49e2-a328-0172703a5f21" />
<img width="1173" height="618" alt="Screenshot 2026-12-16 154020" src="https://github.com/user-attachments/assets/96f45bbf-5fa4-487f-8d8c-398e684ae247" />


## Project Title

**OrdersManagementSystem**

An orders management **REST API** built with **ASP.NET Core**, **Onion Architecture**, **Entity Framework Core**, and **SQL**.

## What the Project Does

- **Manages Users:** Provides RESTful API endpoints (`UserController`) to handle user-related operations such as registering new user and log in.
- **Manages Categories:** Provides RESTful API endpoints (`CategoryController`) to handle category-related operations.
- **Manages Products:** Provides RESTful API endpoints (`ProductController`) to handle product-related operations.
- **Manages Orders:** Provides RESTful API endpoints (`OrderController`) to handle order-related operations.
- **Handles Data Persistence:** Stores and retrieves data from **SQL Server** using **Entity Framework Core**.
- **Separates Concerns:** Uses **Onion Architecture** across `Domain`, `Application`, `Infrastructure`, and `Presentation(Orders)` layers so business logic stays independent from the database and API layer.
- **Supports Reporting & DTOs:** Maps entities to DTOs and provides structured data models for API responses.

## Why the Project Is Useful

- **Centralizes Core E-Commerce Workflows:** Brings user registration/login, categories, products, and order management together in one consistent REST API.
- **Clean & Maintainable Architecture:** Using **Onion Architecture** separates `Domain`, `Application`, `Infrastructure`, and `Orders`, making it easy to update database logic or add new features without breaking business rules.
- **Ready to Integrate:** Exposes structured DTO responses and standard RESTful endpoints that any web, mobile, or frontend client can consume.
- **Reliable Data Management:** Combines **Entity Framework Core** with **SQL Server** and custom SQL queries for structured storage and reporting.
  
## Project Structure

- **Application** — Application layer logic, DTOs, mappings, and base API abstractions(Interfaces).
- **Domain** — Core entities.
- **Infrastructure** — Data access, EF Core configurations, repositories and Services.
- **Orders** — API/presentation entry point and controllers (e.g., `OrderController`).

## Tech Stack

- **Language:** C#, SQLServer
- **Architecture:** Onion Architecture
- **Data Access:** Entity Framework Core & SQL queries

## Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or SQL Server Express / LocalDB)
- Visual Studio, JetBrains Rider, or VS Code

### Installation

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/devnahedmahmoud-stack/OrdersManagementSystem.git](https://github.com/devnahedmahmoud-stack/OrdersManagementSystem.git)
   cd OrdersManagementSystem

## Maintainers & Contributors

- **Maintainer:** **Nahed Mahmoud** ([devnahedmahmoud-stack](https://github.com/devnahedmahmoud-stack))
- **Contributors:** Contributions are welcome! See [Pull requests](https://github.com/devnahedmahmoud-stack/OrdersManagementSystem/pulls) for active submissions or open an issue in [Issues](https://github.com/devnahedmahmoud-stack/OrdersManagementSystem/issues) to propose changes.
