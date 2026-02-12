using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace GerenciamentoFarmacia
{
    public abstract class Medication
    {
        public string Name { get; set; }
        public string Barcode { get; set; }
        public string Manufacturer { get; set; }
        public DateOnly ExpirationDate { get; set; }
        public int Id { get; set; }
        public int InventoryCount { get; set; }

        public Medication(string name, string barcode, string manufacturer, DateOnly expirationDate, int id, int inventoryCount)
        {
            Name = name;
            Barcode = barcode;
            Manufacturer = manufacturer;
            ExpirationDate = expirationDate;
            Id = id;
            InventoryCount = inventoryCount;
        }
        public abstract decimal CalculateSalePrice();
        public abstract decimal CalculateManufacturingPrice();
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
