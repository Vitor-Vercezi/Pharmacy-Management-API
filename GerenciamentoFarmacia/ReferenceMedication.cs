using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace GerenciamentoFarmacia
{
    public class ReferenceMedication : Medication
    {
        public string OriginalBrand { get; set; }
        public string Patent { get; set; }
        public decimal FactoryPrice { get; set; }
        public decimal ImportCost { get; set; }
        public decimal AdditionalTax { get; set; }
        public bool RequiresPrescription { get; set; }

        public ReferenceMedication(string originalBrand, string patent, decimal factoryPrice, decimal importCost, decimal additionalTax, bool requirePrescription, string name, string barcode, string manufacturer, DateOnly expirationDate, int id, int inventoryCount)
        : base(name, barcode, manufacturer, expirationDate, id, inventoryCount)
        {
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
            Console.WriteLine("Tipo: Medicamento de Referencia");
            base.ExibirDetalhes();
            Console.WriteLine($"Marca Original: {OriginalBrand}");
            Console.WriteLine($"Patente: {Patent}");
            Console.WriteLine($"Exige Receita: {(RequiresPrescription ? "Sim" : "Não")}");
        }

    }
}
