using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace PharmacyManagement
{
    public class ReferenceMedication : Medication
    {
        public string OriginalBrand { get; private set; }
        public string Patent { get; private set; }
        public decimal FactoryPrice { get; private set; }
        public decimal ImportCost { get; private set; }
        public decimal AdditionalTax { get; private set; }
        public bool RequiresPrescription { get; private set; }

        public ReferenceMedication(string originalBrand, string patent, decimal factoryPrice, decimal importCost, decimal additionalTax, bool requirePrescription, string name, string barcode, string manufacturer, DateOnly expirationDate, int id, int inventoryCount)
        : base(name, barcode, manufacturer, expirationDate, id, inventoryCount)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(originalBrand, nameof(originalBrand));
            ArgumentException.ThrowIfNullOrWhiteSpace(patent, nameof(patent));

            ArgumentOutOfRangeException.ThrowIfNegative(factoryPrice, nameof(factoryPrice));
            ArgumentOutOfRangeException.ThrowIfNegative(importCost, nameof(importCost));
            ArgumentOutOfRangeException.ThrowIfNegative(additionalTax, nameof(additionalTax));

            OriginalBrand = originalBrand;
            Patent = patent;
            FactoryPrice = factoryPrice;
            ImportCost = importCost;    
            AdditionalTax = additionalTax;
            RequiresPrescription = requirePrescription;

        }

        public override decimal CalculateSalePrice()
        {
            decimal price = (FactoryPrice + ImportCost) * 1.55m;
            price += AdditionalTax;
            price = price * 1.18m;
            if (RequiresPrescription)
            {
                price += 5.0m;
            }
            return Math.Round(price, 2);
        }
        public override decimal CalculateManufacturingPrice()
        {
            decimal manufacturing = FactoryPrice + ImportCost + AdditionalTax;
            return Math.Round(manufacturing, 2);

        }

        public override void ShowDetails()
        {
            Console.WriteLine("Tipo: Medicamento de Referência");
            base.ShowDetails();
            Console.WriteLine($"Marca Original: {OriginalBrand}");
            Console.WriteLine($"Patente: {Patent}");
            Console.WriteLine($"Exige Receita: {(RequiresPrescription ? "Sim" : "Não")}");
        }

    }
}
