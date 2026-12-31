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
- Visual Studio

### Installation

- **Clone the repository:**
   ```bash
   git clone [https://github.com/devnahedmahmoud-stack/OrdersManagementSystem.git](https://github.com/devnahedmahmoud-stack/OrdersManagementSystem.git)
   cd OrdersManagementSystem
  ```
## Usage

  - **Run the API**

    Start the API from the `Orders` project using the [.NET CLI](https://dotnet.microsoft.com/download) or Visual Studio:

    ```bash
    dotnet run --project Orders
    ```
  - **Explore Endpoints (Swagger / Postman)**
      **demo test accounts** :  
    - **Admin**:
      email: admin@orders.com,
      passWord: Orders!123
      
    - **Customer**:
      email: nahed@orders.com,
      passWord: nahed2026
    
      - **User Management (User)**    
          - **Registration ( Post /api/User/register)(complete)**: As a Customer, I want to create an account with my FullName,Email, and Password so that I can place orders and track my history, done when give valid FullName, Email, and Password and submit the form; the account is created with a hashed password and a confirmation response is returned; duplicate emails are rejected.
      
          - **LogIn (Post /api/User/login)(complete)**: As a Customer, I want to log in and log out securely so that my   personal   details and order history remain private, done when a registered user has valid credentials log in token is created; invalid credentials fail with an unauthorized error.
      
          - **View all registered users (Get	/api/User)(complete)**: As an Admin, I want to view a list of all registered users and active accounts so that I can track the system users, done when an admin is logged in; the users list loads.

      - **Category Management (Category)**
          - **Browse Categories (Get /api/Category)(complete)**: As a Customer, I want to browse a list of product categories so that I can easily find the type of items I'm looking for, done when there are categories and a customer requests the category list; categories are returned with their ids and names.

  	      - **Create Category (Post /api/Category)(complete)**: As an Admin, I want to create new categories with a name so that I can organize new product lines, done when an admin submits a unique category name, the category is saved; duplicate names are rejected.

          - **Edit Category (Patch /api/Category/{id})(complete) / Delete Category (Delete /api/Category/{id})(complete)**: As an Admin, I want to update or delete categories (while safely handling or reassigning linked products) so that the catalog stays accurate, done when an admin edits a category, updates save immediately and duplicate names are rejected, when an admin deletes a category that has products deletion is blocked or requires reassignment so no orphaned products remain.

      - **Product Management (Product)**
          -	**View Catalog (Get /api/Product/SearchProductsbyCategory)(complete)** : As a Customer, I want to filter by category so that I can quickly find what I need, done when a user filters by category only matching products are returned in a paginated response.

          - **Search (Get /api/Product)(complete)** : As a Customer, I want to search for products by name or filters by price range so that I can quickly find what I need, done when a user searches by name or filters by price range only matching products are returned in a paginated response.

      	  - **Product Details (Get /api/Product/{id})(complete)** : As a Customer, I want to view a product's full details (Name, Price and Category) so that I can decide whether to buy it, done when a user opens product details name, price and category info are displayed if it exists otherwise return not found.

          - **Create (Post /api/Product)(complete)**: As an Admin, I want to add new products linked to a category with details (Name, Price and Category) so that the storefront reflects current inventory done when an admin provides valid product data referencing an existing CategoryId and non-negative price the product is created; duplicate names, invalid category IDs or negative prices are rejected.

          - **Update Product (Patch /api/Product/{id})(complete)** : As an Admin, I want to update existing product details (Name, Price and Category) so that the storefront reflects current inventory done when an admin provides valid product data referencing an existing CategoryId and non-negative price the product is updated; duplicate names, invalid category IDs or negative prices are rejected.

          - **Delete Product (Delete /api/Product/{id})(complete)** : As an Admin, I want to remove products so that users cannot order unavailable items, done when an admin deletes a product it becomes hidden while existing OrderItems remain related.

      - **Order Management(Order)**
          - **Place Order (Post /api/Order)(complete)**: As a Customer, I want to submit my order containing my selected OrderItems so that my purchase is finalized and my total is calculated done when a customer has one or more valid OrderItems and submit the order; total is calculated from OrderItems and the Order is created.
            
          - **Edit Order (Put /api/Order/{id})(complete)**: As a Customer, I want to edit my order items, so that my order has my new selected items and my total is calculated, done when a customer edit their own existing order and has one or more valid OrderItems, total is calculated from OrderItems and the Order is updated ; editing another user's order or a non-existent order is rejected.
                   
          - **Delete Order (Delete /api/Order/{id})(complete)**: As a Customer, I want to delete my order so that I can remove it when I no longer need it. Done when a customer requests to delete their own existing order, the order is removed ; deleting another user's order or a non-existent order is rejected.
            
          - **View system Orders (Get /api/Order)(complete)** : As an Admin, I want to review orders so that i can track orders, done when an admin view orders returned in a paginated response.
          
          - **View Order History (Get /api/Order/GetCustomerOrders)(complete)**: As a Customer, I want to view a list of my past orders orderNo, date, and total so that I can keep track of my spending done when a customer has past orders and open order history only their own orders are listed with  orderNo, date and total.

          - **Order Details (Get /api/Order/GetOrderDetails)(complete)**: As a Customer, I want to open a specific order to see the exact list of OrderItems (product name, quantity, price) so that I can verify what I bought, done when a customer owns an order and open its details it shows product name, quantity, Price, can not view an order related to another user .

## Maintainers & Contributors

- **Maintainer:** **Nahed Mahmoud** ([devnahedmahmoud-stack](https://github.com/devnahedmahmoud-stack))
- **Contributors:** Contributions are welcome! See [Pull requests](https://github.com/devnahedmahmoud-stack/OrdersManagementSystem/pulls) for active submissions or open an issue in [Issues](https://github.com/devnahedmahmoud-stack/OrdersManagementSystem/issues) to propose changes.
