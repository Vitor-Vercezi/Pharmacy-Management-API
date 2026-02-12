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
        public static bool EAN13Validator(string code)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length != 13)
                return false;

            bool numberVerification = code.All(char.IsDigit);
            if (!numberVerification)
                return false;

            int Even = 0;
            int Odd = 0;
            for (int i = 0; i < 12; ++i)
            {
                int digit = code[i] - '0';
                if ((i + 1) % 2 == 0)
                {
                    Even += digit;
                }
                else
                {
                    Odd += digit;
                }
            }
            int total = Odd + (Even * 3);
            int remainder = total % 10;
            int checkDigit = (remainder == 0) ? 0 : (10 - remainder);
            return checkDigit == (code[12] - '0');
        }
    }
}
