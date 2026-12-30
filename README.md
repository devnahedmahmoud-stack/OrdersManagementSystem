Project Title

**OrdersManagementSystem**

An orders management backend built with an **Onion Architecture** layout using **C#** , **EF Core** and **SQL** .

## Project Structure

- **Application** — Application layer logic, DTOs, mappings, and base API abstractions (`BaseApiController`, `ClaimsPrincipalExtensions`).
- **Domain** — Core entities, contracts, and domain rules.
- **Infrastructure** — Data access, EF Core configurations, repositories, and query/reporting DTOs (e.g., `CustomerTotalOrdersDto`, `GetCustomerTotalOrders`, `GetOrdersDuring...`).
- **Orders** — API/presentation entry point and controllers (e.g., `OrderController`).

## Tech Stack

- **Language:** C#, T-SQL
- **Architecture:** Onion Architecture
- **Data Access:** Entity Framework Core & SQL queries

## Getting Started

1. Clone the repository:
   ```bash
   git clone [https://github.com/devnahedmahmoud-stack/OrdersManagementSystem.git](https://github.com/devnahedmahmoud-stack/OrdersManagementSystem.git)
   cd OrdersManagementSystem
