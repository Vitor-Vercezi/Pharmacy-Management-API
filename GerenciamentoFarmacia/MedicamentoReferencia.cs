using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoFarmacia
{
    public class MedicamentoReferencia : Medicamento
    {
        public string MarcaOriginal { get; set; }
        public string Patente { get; set; }
        public double PrecoFabrica { get; set; }
        public double CustoImportacao { get; set; }
        public double ImpostoAdicional { get; set; }
        public bool ExigeReceita { get; set; }

        public MedicamentoReferencia(string marcaOriginal, string patente, double precoFabrica, double custoImportacao, double impostoAdicional, bool exigeReceita, string nome, string codigo, string fabricante, DateOnly data, int id, int quantidade)
        : base(nome, codigo, fabricante, data, id, quantidade)
        {
            MarcaOriginal = marcaOriginal;
            Patente = patente;
            PrecoFabrica = precoFabrica;
            CustoImportacao = custoImportacao;
            ImpostoAdicional = impostoAdicional;
            ExigeReceita = exigeReceita;

        }

        public override double CalcularPrecoVenda()
        {
            return 0;
        }

    }
}
