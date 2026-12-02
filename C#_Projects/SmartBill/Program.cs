using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBill
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string greet = "Welcome Sir";
            Console.WriteLine(greet);
            Console.Write("How Much a Meal : ");
            decimal price = decimal.Parse(Console.ReadLine()); //this is a price of meal
            Console.Write("How Much a People : ");
            int people = int.Parse(Console.ReadLine());  // this is a peaple
            Console.Write("The Tip (You Must input a %) : ");
            decimal tip = decimal.Parse(Console.ReadLine()); // this is a tip of meal
            decimal money_tip = (price * tip) / 100; // this is a tip of meal
            decimal totla = money_tip + price; // this is a total of meal and tip
            decimal pay_p = totla / people; // this is A person's Pay
            Console.WriteLine("The Price of Meal is : " + price);
            Console.WriteLine("The Tip is : " + money_tip);
            Console.WriteLine("Total is : " + totla);
            Console.WriteLine("A Person's Pay : " + pay_p);



        }
    }
}
