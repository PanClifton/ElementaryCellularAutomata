using ElementaryCellulaAutomata.Business.Models;
using ElementaryCellulaAutomata.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementaryCellulaAutomata.Business.Creators
{
    public class RuleSetCreator
    {
        public RuleSet CreateRulset(int ruleNumber)
        {
            var value = DecimalToBinary(ruleNumber);
            var rules = new int[value.Length];
            for (int i = 0; i < value.Length; i++)
            {
              rules[i] =  int.Parse(value[i].ToString());
            }
            return RuleSet.Create(rules);

        }

        private string DecimalToBinary(int decimalNumber)
        {
            int desiredLength = 8;
            if (decimalNumber == 0)
            {
                return "0".PadLeft(desiredLength, '0');
            }

            string binary = "";

            while (decimalNumber > 0)
            {
                int remainder = decimalNumber % 2;
                binary = remainder + binary;
                decimalNumber /= 2;
            }

            return binary.PadLeft(desiredLength, '0');
        }


    }
}
