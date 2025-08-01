namespace mssa_2._3_tipcalc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the bill total: "); 
            if (!decimal.TryParse(Console.ReadLine(), out decimal billTotal) || billTotal < 0)
            {
                Console.WriteLine("Invalid bill total. Please enter a positive number.");
                return;
            }

            Console.Write("Enter the tip percentage: "); 
            if (!decimal.TryParse(Console.ReadLine(), out decimal tipPercent) || tipPercent < 0)
            {
                Console.WriteLine("Invalid tip percentage. Please enter a positive number.");
                return;
            }

            decimal tipAmount = billTotal * tipPercent / 100;
            decimal grandTotal = billTotal + tipAmount;

            Console.WriteLine($"Tip amount: {tipAmount:C}"); 
            Console.WriteLine($"Grand total: {grandTotal:C}"); 
        }
    }
}
