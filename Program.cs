namespace task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Islam's Carpet Cleaning Service!");
            Console.WriteLine("We are happy to provide you with a cleaning estimate.");
            Console.WriteLine("===================================");

            Console.Write("Enter number of small carpets: ");
            int small = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter number of large carpets: ");
            int large = Convert.ToInt32(Console.ReadLine());

            double priceSmall = 25;
            double priceLarge = 35;
            double taxRate = 0.06;

            double cost = (small * priceSmall) + (large * priceLarge);
            double tax = cost * taxRate;
            double total = cost + tax;

            Console.WriteLine();
            Console.WriteLine("Estimate for carpet cleaning service");
            Console.WriteLine("Number of small carpets: " + small);
            Console.WriteLine("Number of large carpets: " + large);
            Console.WriteLine("Price per small room: $" + priceSmall);
            Console.WriteLine("Price per large room: $" + priceLarge);
            Console.WriteLine("Cost : $" + cost);
            Console.WriteLine("Tax : $" + tax);
            Console.WriteLine("===================================");
            Console.WriteLine("Total estimate: $" + total);
            Console.WriteLine("This estimate is valid for 30 days");
            Console.WriteLine("<Thanks>");
        }
    }
}
