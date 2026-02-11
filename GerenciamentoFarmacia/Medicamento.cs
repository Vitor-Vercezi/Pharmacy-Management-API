using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoFarmacia
{
    internal class Medicamento
    {
        public string nomeMedicamento { get; set; }
        public string codigoBarras { get; set; }
        public string fabricante { get; set; }
        public string dataValidade { get; set; }
        public int id { get; set; }
        public int quantidadeEstoque { get; set; }


    }
}
