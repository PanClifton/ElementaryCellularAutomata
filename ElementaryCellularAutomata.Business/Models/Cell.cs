using System.Drawing;

namespace ElementaryCellularAutomata.Models
{
    public record Cell
    {
        public static readonly int Height = 3;
        public static readonly int Width = 3;
        public int State { get; }
        public Point Point { get; } = new Point(Width, Height);

        private Cell(int state)
        {
            State = state;
        }

        public static Cell Init(int state)
        {
            return new Cell(state);
        }

        public static Cell InitRandom(int onStateLikelihood = 50)
        {
            if (new Random().Next(0, 100) < onStateLikelihood)
            {
                return new Cell(1);
            }

            return new Cell(0);
        }

        public Color GetColor()
        {
            if (State == 0)
            {
                return Color.White;
            }

            return Color.Black;
        }
    }
}
