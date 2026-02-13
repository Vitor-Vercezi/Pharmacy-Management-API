using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmacyManagement
{
    public static class BarcodeValidator
    {
        public static bool IsValidEan13(string code)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length != 13)
                return false;

            if (!code.All(char.IsDigit))
                return false;

            int sum = 0;
            for (int i = 0; i < 12; ++i)
            {
                int digit = code[i] - '0';

                int weight = (i % 2 == 0) ? 1 : 3;
                sum += digit * weight;
            }
            int remainder = sum % 10;
            int checkDigit = (remainder == 0) ? 0 : (10 - remainder);
            return checkDigit == (code[12] - '0');
        }
    }
}
