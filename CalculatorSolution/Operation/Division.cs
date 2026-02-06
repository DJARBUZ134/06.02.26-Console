using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator.Operations
{
    public class Division : Operation
    {
        public override string Name => "Деление";
        public override char Symbol => '/';

        public override double Execute(double a, double b)
        {
            if (b == 0)
                throw new ArgumentException("Деление на 0 не возможно");
            return a / b;
        }
    }
}

