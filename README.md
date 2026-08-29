# Inventory Management System

A simple **console-based Inventory Management System built with C#**.

This project was developed as part of **Week 6** of my software development learning roadmap. The main purpose was to practice **interfaces, dependency thinking, dependency injection, separation of responsibilities, and basic business logic**.

## Features

* Add a new product
* Prevent duplicate product IDs
* Remove a product
* Show all products
* Search for a product by ID
* Add stock
* Remove stock
* Prevent removing more stock than available
* Validate stock quantity
* Show low-stock products
* Initial test products for testing

## Project Structure

```text
InventoryManagementSystem/
│
├── Models/
│   └── Product.cs
│
├── Interface/
│   └── IProductRepository.cs
│
├── Repository/
│   └── ProductRepository.cs
│
├── Services/
│   └── InventoryService.cs
│
└── Program.cs
```

## Architecture

The project follows a simple layered structure:

```text
Program
   ↓
InventoryService
   ↓
IProductRepository
   ↓
ProductRepository
   ↓
List<Product>
```

### Program

`Program.cs` is responsible for:

* Displaying the menu
* Reading user input
* Creating products
* Calling the service
* Displaying results

### InventoryService

`InventoryService` contains the main **business logic**.

Examples:

* Check whether a product already exists
* Validate stock quantity
* Prevent removing more stock than available
* Find low-stock products

### IProductRepository

`IProductRepository` defines the repository contract.

```csharp
public interface IProductRepository
{
    void Add(Product product);
    void Remove(int id);
    Product? GetById(int id);
    List<Product> GetAll();
}
```

The interface describes **what the repository can do**, but does not define how the data is stored.

### ProductRepository

`ProductRepository` implements `IProductRepository`.

For this project, products are stored in an in-memory `List<Product>`.

```csharp
public class ProductRepository : IProductRepository
{
    private readonly List<Product> products = new();
}
```

## Dependency Injection

One of the main concepts learned in this project was **dependency injection**.

The `InventoryService` does not create `ProductRepository` itself.

Instead, the repository is provided through the constructor:

```csharp
public InventoryService(IProductRepository repository)
{
    this.repository = repository;
}
```

In `Program.cs`:

```csharp
IProductRepository repository = new ProductRepository();

InventoryService service =
    new InventoryService(repository);
```

This means `InventoryService` depends on the **interface** rather than directly depending on `ProductRepository`.

### Why is this useful?

A different repository implementation could be created later:

```csharp
public class TestProductRepository : IProductRepository
{
    // Different implementation
}
```

Then `Program` could use:

```csharp
IProductRepository repository =
    new TestProductRepository();
```

without changing the `InventoryService`.

This demonstrates **loose coupling** and dependency thinking.

## Business Rules

### Add Product

A product cannot be added if its ID already exists.

```text
Product ID already exists
        ↓
     Reject
```

### Add Stock

The quantity must be greater than zero.

```text
Quantity <= 0
      ↓
   Reject
```

### Remove Stock

The system checks:

1. Quantity is greater than zero
2. Product exists
3. Enough stock is available

For example:

```text
Available stock: 10
Remove:          15

Result: Not allowed
```

### Low Stock

A product is considered low stock when:

```csharp
product.Quantity <= product.MinimumStock
```

LINQ is used to find these products:

```csharp
return products
    .Where(p => p.Quantity <= p.MinimumStock)
    .ToList();
```

## Initial Test Data

The application starts with five products:

| ID | Product      |   Price | Quantity | Minimum Stock |
| -: | ------------ | ------: | -------: | ------------: |
|  1 | Keyboard     |  €35.99 |       10 |             3 |
|  2 | Mouse        |  €19.99 |        4 |             5 |
|  3 | Monitor      | €249.99 |        8 |             2 |
|  4 | USB Cable    |   €8.99 |        2 |             5 |
|  5 | Laptop Stand |  €45.99 |        6 |             3 |

With the initial data, **Mouse** and **USB Cable** should appear in the low-stock list.

## Example Menu

```text
================ INVENTORY SYSTEM ================

1. ADD PRODUCT
2. REMOVE PRODUCT
3. SHOW ALL PRODUCT
4. SEARCH PRODUCT
5. ADD STOCK
6. REMOVE STOCK
7. SHOW LOW STOCK
0. EXIT
```

## What I Learned

This project helped me understand several important software development concepts.

### 1. Interfaces

An interface defines a **contract**.

`IProductRepository` tells the service which repository operations are available without knowing how they are implemented.

### 2. Dependency Thinking

I learned to ask:

> What does this class need in order to do its job?

`InventoryService` needs a product repository, so the repository is provided as a dependency.

### 3. Dependency Injection

Instead of doing this inside `InventoryService`:

```csharp
ProductRepository repository =
    new ProductRepository();
```

the dependency is injected:

```csharp
InventoryService service =
    new InventoryService(repository);
```

### 4. Separation of Responsibilities

Different parts of the application have different responsibilities:

```text
Program
   → User interaction

InventoryService
   → Business rules

IProductRepository
   → Repository contract

ProductRepository
   → Data storage
```

### 5. LINQ

I practiced using LINQ to filter collections:

```csharp
.Where(...)
.ToList()
```

### 6. Debugging

During development I encountered and fixed problems involving:

* Interface accessibility
* Field initialization
* Empty list checking
* Incorrect success messages
* Naming
* Type conversion
* Dependency creation

## Technologies

* C#
* .NET
* Console Application
* LINQ
* Object-Oriented Programming
* Interfaces
* Dependency Injection

## Future Improvements

Possible improvements for a future version:

* Better input validation using `TryParse`
* Separate UI/input handling from `Program`
* Return operation results instead of printing messages inside the service
* Add unit tests
* Save products to a file
* Replace the in-memory repository with a database repository
* Add `TestProductRepository` to demonstrate interchangeable implementations

## Learning Objective

The main objective of this project was not to build a production-ready inventory system.

The goal was to understand:

```text
Interfaces
     ↓
Dependencies
     ↓
Dependency Injection
     ↓
Loose Coupling
     ↓
Separation of Responsibilities
```

This project is part of my **project-driven software development learning roadmap**.
