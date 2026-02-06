using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator.Operations
{
    public class SquareRoot : Operation
    {
        public override string Name => "Квадратный корень";
        public override char Symbol => '√';


        public override double Execute(double a, double b = 0)
        {
            if (a < 0)
                throw new ArgumentException("Отрицательный корень");
            return Math.Sqrt(a);
        }
    }
}
