using ElementaryCellularAutomata.Business.Creators;
using ElementaryCellularAutomata.Business.Generator;
using ElementaryCellularAutomata.Business.Models;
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
            ClearPanel();
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            ClearPanel();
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

        private void Draw(List<Cell[]> generations)
        {
            using Graphics graphics = panelOutcome.CreateGraphics();           

            var positionY = 0;
            foreach (var generation in generations)
            {
                DrawHorizontally(graphics, positionY, generation);
                positionY += Cell.Height;

                if (positionY >= panelOutcome.Height)
                {
                    break;
                }
            }
        }

        private void DrawHorizontally(Graphics graphics, int positionY, Cell[] _cells)
        {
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
    }
}