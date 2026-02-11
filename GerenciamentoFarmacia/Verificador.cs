using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoFarmacia
{
    internal class Verificador
    {
        public static bool ValidarFormatoEAN13(string codigo)   
        {
            if (string.IsNullOrWhiteSpace(codigo) || codigo.Length != 13)
                return false;

            bool verificarNumeros = codigo.All(char.IsDigit);
            if (!verificarNumeros)
                return false;

            int somaPares = 0;
            int somaImpares = 0;
            for (int i = 0; i < 12; ++i)
            {
                int digito = codigo[i] - '0';
                if ((i + 1) % 2 == 0)
                {
                    somaPares += digito;
                }
                else
                {
                    somaImpares += digito;
                }
            }
            int total = somaImpares + (somaPares * 3);
            int resto = total % 10;
            int digitoVerificador = (resto == 0) ? 0 : (10 - resto);
            return digitoVerificador == (codigo[12] - '0');
        }
    }
}
