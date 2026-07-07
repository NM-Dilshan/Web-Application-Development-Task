# Sales Order Management System

Enterprise Sales Order Management System built with ASP.NET Core 8, Entity Framework Core, SQL Server, AutoMapper, Clean Architecture, React 18, Vite, Redux Toolkit, Tailwind CSS, Axios, and React Hook Form.

## Solution Structure

- `SalesOrderAPI/` - backend Clean Architecture solution
- `SalesOrderUI/` - React Vite frontend
- `Database/` - SQL Server schema and seed script

## Backend

### Projects

- `SalesOrderAPI.API`
- `SalesOrderAPI.Application`
- `SalesOrderAPI.Domain`
- `SalesOrderAPI.Infrastructure`
- `SalesOrderAPI.Common`

### API Endpoints

- `GET /api/customers`
- `GET /api/items`
- `GET /api/orders`
- `GET /api/orders/{id}`
- `POST /api/orders`
- `PUT /api/orders/{id}`
- `DELETE /api/orders/{id}`

### Database

- Database name: `SalesOrderDB`
- Tables: `Client`, `Item`, `Orders`, `OrderDetails`
- Seed data: 10 customers, 20 items

## Frontend

### Features

- ERP-style dashboard
- Orders home page with search, sorting, pagination, and delete confirmation
- Sales order create/edit page with dynamic item rows
- Auto totals and print support
- Responsive layout with sidebar and navbar
- Loading states and toast notifications
- 404 page

## Prerequisites

- .NET 8 SDK
- Node.js 18+
- SQL Server or LocalDB

## Backend Setup

```powershell
cd SalesOrderAPI
dotnet restore
```

Run Entity Framework migrations:

```powershell
dotnet tool install --global dotnet-ef
cd SalesOrderAPI\SalesOrderAPI.API
dotnet ef migrations add InitialCreate --project ..\SalesOrderAPI.Infrastructure --startup-project .
dotnet ef database update --project ..\SalesOrderAPI.Infrastructure --startup-project .
```

Run the API:

```powershell
dotnet run --project SalesOrderAPI\SalesOrderAPI.API\SalesOrderAPI.API.csproj
```

Swagger is available in Development mode.

## Frontend Setup

```powershell
cd SalesOrderUI
npm install
npm run dev
```

Set the API base URL by adding a `.env` file if needed:

```env
VITE_API_BASE_URL=https://localhost:5001/api
```

## SQL Script

Use `Database/SalesOrderDB.sql` to create the schema and seed the database.

## Notes

- Customer fields auto-fill from the selected customer and remain editable in the UI.
- Item code and description are kept in sync in the item grid.
- Subtotal, tax total, and grand total update automatically as line items change.
- Print uses the browser `window.print()` flow.