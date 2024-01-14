using ElementaryCellulaAutomata.Business.Creators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementaryCellulaAutomata.Tests.Creators
{
    public class RuleSetCreatorTests
    {
        private readonly RuleSetCreator _subjectUnderTest = new RuleSetCreator();
        [Fact]
        public void CreateRulset_ShouldCreate()
        {
            var result = _subjectUnderTest.CreateRulset(5);
        }
    }
}
