using ElementaryCellularAutomata.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementaryCellularAutomata.Extensions
{
    internal static class Form1Extensions
    {
        internal static void ClearPanel(this Panel panel)
        {
            using Graphics graphics = panel.CreateGraphics();
            graphics.FillRectangle(new SolidBrush(Color.White), 0, 0, panel.Width, panel.Height);
        }

        internal static void Draw(this Graphics graphics, IEnumerable<Cell[]> generations, int maxPositionY)
        {
            var positionY = 0;
            foreach (var generation in generations)
            {
                DrawHorizontally(graphics, positionY, generation);
                positionY += Cell.Height;

                if (positionY >= maxPositionY)
                {
                    break;
                }
            }
        }

        private static void DrawHorizontally(Graphics graphics, int positionY, Cell[] _cells)
        {
            var positionX = 0;
            foreach (Cell cell in _cells)
            {
                graphics.FillRectangle(new SolidBrush(cell.GetColor()), positionX, positionY, cell.Point.X, cell.Point.Y);
                positionX += cell.Point.X;
            }
        }
    }
}
