


using ElementaryCellulaAutomata.Business.Creators;
using ElementaryCellulaAutomata.Business.Generator;
using ElementaryCellulaAutomata.Models;
using System.Text;

namespace ElementaryCellulaAutomata.Tests.Generator
{
    public class NextGenerationCreatorTest
    {
        private readonly NextGenerationCreator _subjectUndeTest = new();

        [Fact]
        public void Create_WhenCalled_ShouldCreate()
        {
            var result = _subjectUndeTest.CreateGeneration(RuleSetCreator.CreateRulset(1), _inputGeneration);
        }

        [Fact]
        public void GenerateFirstGeneration_WhenCalled_ShouldCreate()
        {
            var result = _subjectUndeTest.GenerateFirstGeneration(5);
        }

        [Fact]
        public void Test()
        {
            var result = _subjectUndeTest.DecimalToBinary(1);

            char test = result[2];
        }

        private static Cell[] _inputGeneration => new Cell[]
        {
            Cell.Init(1),
            Cell.Init(0),
            Cell.Init(0),
            Cell.Init(1),
            Cell.Init(0),
            Cell.Init(1),
            Cell.Init(0),
            Cell.Init(0),
            Cell.Init(1),
        };
    }
}
