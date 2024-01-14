using ElementaryCellulaAutomata.Business.Models;
using ElementaryCellulaAutomata.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementaryCellulaAutomata.Business.Generator
{
    public class NextGenerationCreator
    {
        public Cell[] CreateGeneration(Cell[] cells)
        {
            var nextGeneration = new Cell[cells.Length];
            nextGeneration[0] = Create(cells[cells.Length - 1], cells[0], cells[1]);
            nextGeneration[cells.Length - 1] = Create(cells[cells.Length - 2], cells[cells.Length - 1], cells[0]);

            for (int i = 1; i < cells.Length - 1; i++)
            {
                nextGeneration[i] = Create(cells[i - 1], cells[i], cells[i + 1]);
            }

            return nextGeneration;
        }

        public Cell[] CreateGeneration(RuleSet ruleSet, Cell[] cells)
        {
            var nextGeneration = new Cell[cells.Length];
            nextGeneration[0] = Create(ruleSet, cells[cells.Length - 1], cells[0], cells[1]);
            nextGeneration[cells.Length - 1] = Create(ruleSet, cells[cells.Length - 2], cells[cells.Length - 1], cells[0]);

            for (int i = 1; i < cells.Length - 1; i++)
            {
                nextGeneration[i] = Create(ruleSet, cells[i - 1], cells[i], cells[i + 1]);
            }

            return nextGeneration;
        }

        public Cell[] GenerateFirstGeneration(int _neighborhoodLengh)
        {
            var generation = new Cell[_neighborhoodLengh];
            int middlePoint = _neighborhoodLengh / 2;

            for (int i = 0; i < generation.Length; i++)
            {
                if (i == middlePoint)
                {
                    generation[i] = Cell.Init(1);
                }
                else
                {
                    generation[i] = Cell.Init(0);
                }
            }

            return generation;
        }

        public string DecimalToBinary(int decimalNumber)
        {
            int desiredLength = 7;
            if (decimalNumber == 0)
            {
                return "0".PadLeft(desiredLength, '0');
            }

            string binary = "";

            while (decimalNumber > 0)
            {
                int remainder = decimalNumber % 2;
                binary = remainder + binary;
                decimalNumber /= 2;
            }

            return binary.PadLeft(desiredLength, '0');
        }

        private Cell Create(Cell left, Cell me, Cell right)
        {
            if (left.State == 1 && me.State == 1 && right.State == 1) return Cell.Init(0);
            if (left.State == 1 && me.State == 1 && right.State == 0) return Cell.Init(0);
            if (left.State == 1 && me.State == 0 && right.State == 1) return Cell.Init(1);
            if (left.State == 1 && me.State == 0 && right.State == 0) return Cell.Init(1);
            if (left.State == 0 && me.State == 1 && right.State == 1) return Cell.Init(1);
            if (left.State == 0 && me.State == 1 && right.State == 0) return Cell.Init(1);
            if (left.State == 0 && me.State == 0 && right.State == 0) return Cell.Init(0);
            if (left.State == 0 && me.State == 0 && right.State == 1) return Cell.Init(1);
            throw new NotImplementedException();
        }

        private Cell Create(RuleSet ruleSet, Cell left, Cell me, Cell right)
        {
            if (left.State == 1 && me.State == 1 && right.State == 1) return Cell.Init(ruleSet.Value[0]);
            if (left.State == 1 && me.State == 1 && right.State == 0) return Cell.Init(ruleSet.Value[1]);
            if (left.State == 1 && me.State == 0 && right.State == 1) return Cell.Init(ruleSet.Value[2]);
            if (left.State == 1 && me.State == 0 && right.State == 0) return Cell.Init(ruleSet.Value[3]);
            if (left.State == 0 && me.State == 1 && right.State == 1) return Cell.Init(ruleSet.Value[4]);
            if (left.State == 0 && me.State == 1 && right.State == 0) return Cell.Init(ruleSet.Value[5]);
            if (left.State == 0 && me.State == 0 && right.State == 0) return Cell.Init(ruleSet.Value[6]);
            if (left.State == 0 && me.State == 0 && right.State == 1) return Cell.Init(ruleSet.Value[7]);
            throw new NotImplementedException();
        }
    }
}
