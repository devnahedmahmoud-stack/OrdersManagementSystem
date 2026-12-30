<img width="1660" height="621" alt="Screenshot 2026-12-16 212841" src="https://github.com/user-attachments/assets/b0f31757-c292-49e2-a328-0172703a5f21" />
<img width="1173" height="618" alt="Screenshot 2026-12-16 154020" src="https://github.com/user-attachments/assets/96f45bbf-5fa4-487f-8d8c-398e684ae247" />


## Project Title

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
