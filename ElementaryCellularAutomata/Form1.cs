using ElementaryCellularAutomata.Business.Creators;
using ElementaryCellularAutomata.Business.Generator;
using ElementaryCellularAutomata.Business.Models;
using ElementaryCellularAutomata.Extensions;
using ElementaryCellularAutomata.Models;
using System.Diagnostics;
using System.Drawing;

namespace ElementaryCellularAutomata
{
    public partial class Form1 : Form
    {
        private readonly GenerationCreator _nextGenerationCreator = new();

        public Form1()
        {
            InitializeComponent();
            panelOutcome.ClearPanel();
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            panelOutcome.ClearPanel();
            var numberOfGeberaions = int.Parse(tbGenerations.Text);
            var length = int.Parse(tbLenght.Text);
            var ruleNmber = int.Parse(tbRule.Text);

            var rulset = RuleSetCreator.CreateRulset(ruleNmber);
            var stopper = Stopwatch.StartNew();
            var firstGeneration = GeneratGenarations(rulset, numberOfGeberaions, length);
            stopper.Stop();
            var stopperTwo = Stopwatch.StartNew();
            Draw(firstGeneration);
            stopperTwo.Stop();
        }

        private List<Cell[]> GeneratGenarations(RuleSet ruleSet, int numberOFGenerations, int length)
        {
            var generations = new List<Cell[]>
            {
               GetFirstGeneration(length)
            };
            for (int i = 0; i < numberOFGenerations; i++)
            {
                var lastGeneration = generations.Last();
                generations.Add(_nextGenerationCreator.CreateGeneration(ruleSet, lastGeneration));
            }
            return generations;
        }

        private Cell[] GetFirstGeneration(int length)
        {
            Cell[] firstGeneration;
            if (cbFirstGenerationType.Text == GenerationType.Random.ToString())
            {
                firstGeneration = _nextGenerationCreator.GenerateFirstRandomGeneration(length);
            }
            else
            {
                firstGeneration = _nextGenerationCreator.GenerateFirstGeneration(length);
            }

            return firstGeneration;
        }

        private void Draw(IEnumerable<Cell[]> generations)
        {            
            using Graphics graphics = panelOutcome.CreateGraphics();
            graphics.Draw(generations, maxPositionY: panelOutcome.Height);
        }
    }
}