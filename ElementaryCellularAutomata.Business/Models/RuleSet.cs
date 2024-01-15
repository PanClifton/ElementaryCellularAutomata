using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementaryCellularAutomata.Business.Models
{
    public record RuleSet
    {
        public int[] Value { get; }

        private RuleSet(int[] value)
        {
            Value = value;
        }

        public static RuleSet Create(int[] value)
        {
            return new RuleSet(value);
        }
    }
}
