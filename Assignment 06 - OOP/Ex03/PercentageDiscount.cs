using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_06___OOP.Ex03
{
    internal class PercentageDiscount : Discount
    {
        public override double CalculateDiscount(decimal price, int qty)
        {
           return (double)(price * qty) * 0.1; // 10% discount
        }
    }
}
