using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace PharmacyManagement
{
    public class GenericMedication : Medication
    {
        public string ActiveIngredient { get; private set; }
        public string Dosage { get; private set; }
        public int QuantityOfPills { get; private set; }
        public decimal FactoryPrice { get; private set; }

        public GenericMedication(string activeIngredient, string dosage, int quantityOfPills, decimal factoryPrice, string name, string barcode, string manufacturer, DateOnly expirationDate, int id, int inventoryCount)
        : base(name, barcode, manufacturer, expirationDate,  id, inventoryCount)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(activeIngredient, nameof(activeIngredient));
            ArgumentException.ThrowIfNullOrWhiteSpace(dosage, nameof(dosage));

            ArgumentOutOfRangeException.ThrowIfNegative(quantityOfPills, nameof(quantityOfPills));
            ArgumentOutOfRangeException.ThrowIfNegative(factoryPrice, nameof(factoryPrice));

            ActiveIngredient = activeIngredient;
            Dosage = dosage;
            QuantityOfPills = quantityOfPills;
            FactoryPrice = factoryPrice;
        }
        public override decimal CalculateSalePrice()
        {
            decimal price = FactoryPrice * 1.35m;
            price = price * 0.85m;
            if(QuantityOfPills >= 60)
            {
                price += 3.50m;
            }
            return Math.Round(price, 2);
        }
        public override decimal CalculateManufacturingPrice()
        {
            return FactoryPrice;
        }
        public override void ShowDetails()
        {
            Console.WriteLine("Tipo Medicamento: Genérico");
            base.ShowDetails();
            Console.WriteLine($"Princípio Ativo: {ActiveIngredient}");
            Console.WriteLine($"Dosagem: {Dosage}");
            Console.WriteLine($"Quantidade de comprimidos: {QuantityOfPills}");
        }
    }
}
