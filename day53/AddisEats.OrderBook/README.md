# Addis Eats Order Book

A simple C# console application that manages restaurant menu items and customer orders.

## Features

- Menu items with prices in ETB.
- Order lines with quantity validation.
- Orders with automatically calculated totals.
- Store multiple orders using `List<Order>`.
- Filter and sort orders by delivery area.
- Calculate total ETB revenue.
- Identify the busiest menu category.
- Paginate orders with five orders per page.

## Technologies

- C#
- .NET
- LINQ
- Object-Oriented Programming

## Run the project

```bash
dotnet run
```

## Project Structure

```text
AddisEats.OrderBook/
├── Models/
│   ├── MenuItem.cs
│   ├── OrderLine.cs
│   └── Order.cs
├── Services/
│   └── OrderBook.cs
├── Program.cs
└── README.md
```