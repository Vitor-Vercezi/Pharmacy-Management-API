Pharmacy Management System

A robust backend simulation for a Pharmacy Management System, built with C# (.NET 8). 
This project focuses on Object-Oriented Programming (OOP) principles, strict data validation, and clean architecture to simulate real-world pharmaceutical business logic.

Key Features

Advanced Inventory Management: Tracks stock levels, expiration dates, and manufacturing details.
Smart Pricing Engine: Automatically calculates sales prices based on medication type:
  Reference: Factory price + Import costs + Taxes.
  Generic: Discounts applied based on market rules.
  Compounded: Labor time + Ingredient costs + Formula complexity.
Data Integrity: Prevents negative stock, invalid dates, or unauthorized data mutation.
Barcode Validation: Custom algorithm to validate EAN-13 barcodes efficiently.

Technical Highlights
This project was built to demonstrate proficiency in modern software engineering practices:

---

1. Object-Oriented Design (OOP)
  Inheritance & Abstraction: A base `Medication` abstract class defines the contract, while child classes (`ReferenceMedication`, `GenericMedication`, `CompoundedMedication`) implement specific behaviors.
  Polymorphism: The `CalculateSalePrice()` and `ShowDetails()` methods behave differently depending on the object type.
  Encapsulation: Properties use `private set` to ensure immutability from external agents. State changes occur only through controlled methods like `SellFromInventory()` and `Restock()`.

---

3. Clean Code & Defensive Programming
Guard Clauses: Extensive use of `.NET 8` Guard Clauses (e.g., `ArgumentException.ThrowIfNullOrEmpty`) to implement the Fail Fast principle.
Domain Validation: - Prevents creating medications with expiration dates in the past.
Prevents "future" dates for manufacturing/compounding.
Validates EAN-13 checksum logic.
Strong Typing: Usage of `decimal` for currency and `DateOnly` for dates (avoiding the `DateTime` midnight problem).

---

Simulation Scenarios

The `Program.cs` executes a storytelling script that demonstrates:
1. Creation: Instantiating complex objects with strict validation.
2. Reporting: Polymorphic display of inventory details.
3. Transactions: Successful sales and restocking operations.
4. Error Handling: Graceful handling of business errors (e.g., selling more than available stock) and technical errors (e.g., invalid barcodes).

---

How to Run

1. Clone the repository:
   ```bash
   git clone https://github.com/HayziVV/PharmacyManagement.git
