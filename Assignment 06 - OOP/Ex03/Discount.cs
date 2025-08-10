using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_06___OOP.Ex03
{
    abstract class Discount
    {
        public string? Name { get; set; }
        public abstract double CalculateDiscount(decimal price, int qty);
    }
}
