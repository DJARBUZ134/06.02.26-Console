using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator.Operations
{
    public abstract class Operation
    {
        public abstract string Name { get; }
        public abstract char Symbol { get; }

        public abstract double Execute(double a, double b = 0);

        public override string ToString()
        {
            return $"{Name} ({Symbol})";
        }
    }
}
