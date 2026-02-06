using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator.Operations
{
    public class Power : Operation
    {
        public override string Name => "Степень";
        public override char Symbol => '^';

        public override double Execute(double a, double b)
        {
            return Math.Pow(a,b);
        }
    }
}

