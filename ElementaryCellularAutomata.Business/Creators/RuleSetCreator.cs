using ElementaryCellularAutomata.Business.Extensions;
using ElementaryCellularAutomata.Business.Models;

namespace ElementaryCellularAutomata.Business.Creators
{
    public static class RuleSetCreator
    {
        public static RuleSet CreateRulset(int ruleNumber)
        {
            var value = ruleNumber.ToBinaryNumberString();
            var rules = new int[value.Length];
            for (int i = 0; i < value.Length; i++)
            {
                rules[i] = int.Parse(value[i].ToString());
            }
            return RuleSet.Create(rules);
        }
    }
}
