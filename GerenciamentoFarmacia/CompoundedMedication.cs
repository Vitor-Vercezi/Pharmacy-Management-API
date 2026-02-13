using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace PharmacyManagement
{
    public class CompoundedMedication : Medication
    {
        public string ResponsiblePharmacist { get; private set; }
        public string CustomFormula { get; private set; }
        public DateOnly CompoundingDate { get; private set; }
        public decimal IngredientCost { get; private set; }
        public int PreparationTime { get; private set; }
        public int ShelfLife { get; private set; }

        public CompoundedMedication(string responsiblePharmacist, string customFormula, DateOnly compoundingDate, decimal ingredientCost, int preparationTime, int shelfLife, string name, string barcode, string manufacturer, DateOnly expirationDate, int id, int inventoryCount)
        : base(name, barcode, manufacturer, expirationDate, id, inventoryCount)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(responsiblePharmacist, nameof(responsiblePharmacist));
            ArgumentException.ThrowIfNullOrWhiteSpace(customFormula, nameof(customFormula));

            DateOnly minimumDate = DateOnly.FromDateTime(DateTime.Now);
            if (compoundingDate > minimumDate)
            {
                throw new ArgumentOutOfRangeException(nameof(compoundingDate), "Compounding date cannot be in the future.");
            }


            ArgumentOutOfRangeException.ThrowIfNegative(ingredientCost, nameof(ingredientCost));
            ArgumentOutOfRangeException.ThrowIfNegative(preparationTime, nameof(preparationTime));
            ArgumentOutOfRangeException.ThrowIfNegative(shelfLife, nameof(shelfLife));

            ResponsiblePharmacist = responsiblePharmacist;
            CustomFormula = customFormula;
            CompoundingDate = compoundingDate;
            IngredientCost = ingredientCost;
            PreparationTime = preparationTime;
            ShelfLife = shelfLife;
        }


        public override decimal CalculateSalePrice()
        {
            decimal price = IngredientCost * 2.0m;
            price += (PreparationTime * 45.00m);
            price += 25.00m;
            if(ShelfLife <= 30)
            {
                price = price * 1.10m;
            }
            return Math.Round(price, 2);
        }

        public override decimal CalculateManufacturingPrice()
        {
            return Math.Round(IngredientCost + (PreparationTime * 45.00m) + 25.00m);
        }

        public override void ShowDetails()
        {
            Console.WriteLine("Tipo: Medicamento Manipulado");
            base.ShowDetails();
            Console.WriteLine($"Farmacêutico: {ResponsiblePharmacist}");
            Console.WriteLine($"Data Manipulação: {CompoundingDate}");
            Console.WriteLine($"Formula: {CustomFormula}");
            Console.WriteLine($"Tempo de Preparo: {PreparationTime} horas");
            Console.WriteLine($"Validade: {ShelfLife} dias");
        }
    }
}
