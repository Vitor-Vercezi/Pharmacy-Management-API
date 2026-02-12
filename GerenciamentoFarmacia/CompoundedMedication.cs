using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace GerenciamentoFarmacia
{
    public class CompoundedMedication : Medication
    {
        

        public CompoundedMedication(string name, string barcode, string manufacturer, DateOnly expirationDate, int id, int inventoryCount)
        : base(name, barcode, manufacturer, expirationDate, id, inventoryCount)
        {
            
        }
        public override decimal CalculateSalePrice()
        {
            throw new NotImplementedException();
        }

        public override decimal CalculateManufacturingPrice()
        {
            throw new NotImplementedException();
        }

        public override void ShowDetails()
        {
            base.ShowDetails();
        }
    }
}
