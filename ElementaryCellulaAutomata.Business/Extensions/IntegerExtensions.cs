using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementaryCellulaAutomata.Business.Extensions
{
    internal static class IntegerExtensions
    {
        const int BINARY_STRING_LENGTH = 8;

        internal static string ToBinaryNumberString(this int me)
        {
            if (me == 0)
            {
                return "0".PadLeft(BINARY_STRING_LENGTH, '0');
            }

            var binary = string.Empty;

            while (me > 0)
            {
                int remainder = me % 2;
                binary = remainder + binary;
                me /= 2;
            }

            return binary.PadLeft(BINARY_STRING_LENGTH, '0');
        }
    }
}
