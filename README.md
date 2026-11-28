# Pharmacy Management System

A backend simulation for a Pharmacy Management System, built with **C# (.NET 8)**.
This project focuses on Object-Oriented Programming (OOP) principles, strict data validation, and clean domain modeling to simulate pharmaceutical business rules.

## ✨ Key Features

- **Inventory Management:** Tracks stock levels, expiration dates, and manufacturing details.
- **Smart Pricing Engine:** Calculates sales prices based on medication type:
  - **Reference:** Factory price + import costs + taxes.
  - **Generic:** Market discount rules applied over factory price.
  - **Compounded:** Labor time + ingredient costs + formula complexity.
- **Data Integrity:** Prevents negative stock, invalid dates, or unauthorized external mutation.
- **Barcode Validation:** Custom EAN-13 checksum validation algorithm.

## 🛠️ Technical Highlights

### 1. Object-Oriented Design (OOP)
- **Inheritance & Abstraction:** Base `Medication` abstract class defines the contract, while `ReferenceMedication`, `GenericMedication`, and `CompoundedMedication` implement specific pricing and display rules.
- **Polymorphism:** `CalculateSalePrice()` and `ShowDetails()` adapt behavior per medication subtype.
- **Encapsulation:** Properties use `private set`, with state transitions controlled through `SellFromInventory()` and `Restock()`.

### 2. Clean Code & Defensive Programming
- **Guard Clauses:** Uses .NET Guard Clauses (e.g., `ArgumentException.ThrowIfNullOrEmpty`) to fail fast.
- **Domain Validation:** Blocks past expiration dates, future manufacturing dates, and invalid EAN-13 barcodes.
- **Strong Typing:** Uses `decimal` for currency and `DateOnly` for dates.

## 🎮 Simulation Scenarios

`Program.cs` executes an end-to-end demonstration:
1. **Creation:** Instantiating valid medication objects with domain checks.
2. **Reporting:** Polymorphic display of inventory details.
3. **Transactions:** Valid sales and restocking operations.
4. **Error Handling:** Handling insufficient stock and invalid EAN-13 barcodes gracefully.

## 🚀 How to Run

1. Make sure you have the **.NET 8 SDK** (or newer compatible .NET SDK) installed.
2. Clone the repository and run:
   ```bash
   git clone https://github.com/Vitor-Vercezi/Pharmacy-Management-API.git
   cd Pharmacy-Management-API/PharmacyManagement
   dotnet run
   ```
