using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace PharmacyManagement
{
    public abstract class Medication
    {
        public string Name { get; private set; }
        public string Barcode { get; private set; }
        public string Manufacturer { get; private set; }
        public DateOnly ExpirationDate { get; private set; }
        public int Id { get; private set; }
        public int InventoryCount { get; private set; }
        public Medication(string name, string barcode, string manufacturer, DateOnly expirationDate, int id, int inventoryCount)
        {
            ArgumentException.ThrowIfNullOrEmpty(name);
            if (!BarcodeValidator.IsValidEan13(barcode))
            {
                throw new ArgumentException("Invalid EAN-13 barcode format.).", nameof(barcode));
            }
            ArgumentException.ThrowIfNullOrEmpty(manufacturer);

            DateOnly minimumDate = DateOnly.FromDateTime(DateTime.Now);
            ArgumentOutOfRangeException.ThrowIfLessThan(expirationDate, minimumDate, nameof(expirationDate));

            ArgumentOutOfRangeException.ThrowIfNegative(id);
            ArgumentOutOfRangeException.ThrowIfNegative(inventoryCount);

            Name = name;
            Barcode = barcode;
            Manufacturer = manufacturer;
            ExpirationDate = expirationDate;
            Id = id;
            InventoryCount = inventoryCount;
        }
        public abstract decimal CalculateSalePrice();
        public abstract decimal CalculateManufacturingPrice();
        public void SellFromInventory(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
            if (quantity > InventoryCount)
                throw new ArgumentOutOfRangeException(nameof(quantity), $"Insufficient inventory. Current stock: {InventoryCount}");
            InventoryCount -= quantity;
        }
        public void Restock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
            InventoryCount += quantity;
        }

        public virtual void ShowDetails()
        {
            Console.WriteLine($"Preço de venda: {CalculateSalePrice().ToString("C2")}");
            Console.WriteLine($"Preço de Fabricação: {CalculateManufacturingPrice().ToString("C2")}");
            Console.WriteLine($"ID: {Id} | Nome: {Name}");
            Console.WriteLine($"Fabricante: {Manufacturer}");
            Console.WriteLine($"Codigo Barras: {Barcode}");
            Console.WriteLine($"Validade: {ExpirationDate}");
            Console.WriteLine($"Quantidade em estoque: {InventoryCount}");
            if (InventoryCount > 0)
                Console.WriteLine("Status: Em estoque");
            else
                Console.WriteLine("Status: Fora de estoque");

            DateOnly check = DateOnly.FromDateTime(DateTime.Now);
            if (ExpirationDate < check)
            {
                Console.WriteLine("Medicamento vencido!!!!!!");
            }
            else if (ExpirationDate <= check.AddDays(30))
            {
                Console.WriteLine("Medicamento proximo do vencimento!!!!!");
            }
        }
    }
}
