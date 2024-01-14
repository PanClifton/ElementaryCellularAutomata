using ElementaryCellulaAutomata.Business.Creators;
using ElementaryCellulaAutomata.Business.Generator;
using ElementaryCellulaAutomata.Business.Models;
using ElementaryCellulaAutomata.Models;
using System.Drawing;

namespace ElementaryCellulaAutomata
{
    public partial class Form1 : Form
    {
        private const int NeighborhoodLengh = 100;
        private const int NumberOfGenerations = 100;
        private readonly NextGenerationCreator _nextGenerationCreator = new();
        private readonly RuleSetCreator _ruleSetCreator = new RuleSetCreator();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            ClearPanel();
            var numberOfGeberaions = int.Parse(tbGenerations.Text);
            var length = int.Parse(tbLenght.Text);
            var ruleNmber= int.Parse(tbRule.Text);
            var rulset = _ruleSetCreator.CreateRulset(ruleNmber);
            var firstGeneration = GeneratGenarations(rulset, numberOfGeberaions, length);
            Draw(firstGeneration);
        }

        private List<Cell[]> GeneratGenarations(int numberOFGenerations, int length)
        {
            var generations = new List<Cell[]>
            {
               _nextGenerationCreator.GenerateFirstGeneration(length)
            };
            for (int i = 0; i < numberOFGenerations; i++)
            {
                var lastGeneration = generations.Last();
                generations.Add(_nextGenerationCreator.CreateGeneration(lastGeneration));
            }
            return generations;
        }

        private List<Cell[]> GeneratGenarations(RuleSet ruleSet, int numberOFGenerations, int length)
        {
            var generations = new List<Cell[]>
            {
               _nextGenerationCreator.GenerateFirstGeneration(length)
            };
            for (int i = 0; i < numberOFGenerations; i++)
            {
                var lastGeneration = generations.Last();
                generations.Add(_nextGenerationCreator.CreateGeneration(ruleSet, lastGeneration));
            }
            return generations;
        }

        private void Draw(List<Cell[]> generations)
        {
            var positionY = 0;
            foreach (var generation in generations)
            {
                Draw(positionY, generation);
                positionY += Cell.Height;

                if (positionY >= panelOutcome.Height)
                {
                    break;
                }
            }
        }

        private void Draw(int positionY, Cell[] _cells)
        {
            using Graphics graphics = panelOutcome.CreateGraphics();
            var positionX = 0;
            foreach (Cell cell in _cells)
            {
                graphics.FillRectangle(new SolidBrush(cell.GetColor()), positionX, positionY, cell.Point.X, cell.Point.Y);
                positionX += cell.Point.X;
            }
        }

        private void ClearPanel()
        {
            using Graphics graphics = panelOutcome.CreateGraphics();
            graphics.FillRectangle(new SolidBrush(Color.White), 0, 0, panelOutcome.Width, panelOutcome.Height);

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}