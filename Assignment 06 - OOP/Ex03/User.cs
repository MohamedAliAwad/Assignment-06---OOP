using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_06___OOP.Ex03
{
    abstract class User
    {
        public string? UserName { get; set; }
        abstract public void GetDiscount(decimal price, int qty);

    }

    

    class RegularUser : User
    {
        PercentageDiscount discount = new PercentageDiscount();
        public override void GetDiscount(decimal price, int qty)
        {
            Console.WriteLine($"Discount {discount.CalculateDiscount(price, qty)}");

        }
    }

    class PremiumUser : User
    {
        FlatDiscount discount = new FlatDiscount();
        public override void GetDiscount(decimal price, int qty)
        {
            Console.WriteLine($"Discount {discount.CalculateDiscount(price, qty)}");
        }
    }

    class GuestUser : User
    {
        public override void GetDiscount(decimal price, int qty)
        {
            Console.WriteLine("No discount applied");
        }
    }
}
