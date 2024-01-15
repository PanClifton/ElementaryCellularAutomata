


using ElementaryCellularAutomata.Business.Creators;
using ElementaryCellularAutomata.Business.Generator;
using ElementaryCellularAutomata.Models;
using System.Text;

namespace ElementaryCellularAutomata.Tests.Generator
{
    public class GenerationCreatorTests
    {
        private readonly GenerationCreator _subjectUndeTest = new();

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
