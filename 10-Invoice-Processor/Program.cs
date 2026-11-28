namespace _10_Invoice_Processor;

class Program
{

    /// <summary>
    /// Displays the welcome header banner and available discount tiers for the invoice processor.
    /// </summary>
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("======================================================");
        Console.WriteLine("          Tiered Discount Invoice Processor");
        Console.WriteLine("======================================================");
        Console.WriteLine("Discount Tiers:");
        Console.WriteLine("  [A] Tier A -> 20% Discount");
        Console.WriteLine("  [B] Tier B -> 10% Discount");
        Console.WriteLine("  [C] Tier C ->  0% Discount (No Discount)");
        Console.WriteLine("======================================================");
    }

    /// <summary>
    /// Prompts the user repeatedly until a single valid character is entered.
    /// </summary>
    /// <param name="message">The prompt message displayed to the user.</param>
    /// <returns>An uppercase single character entered by the user.</returns>
    static char ReadChar(string message)
    {
        char letter;
        bool isValid;

        do
        {
            Console.Write(message);
            isValid = char.TryParse(Console.ReadLine(), out letter);

            if (!isValid)
            {
                Console.WriteLine("Error......! Please enter a single character.");
            }
        } while (!isValid);

        return char.ToUpper(letter);
    }

    /// <summary>
    /// Prompts the user repeatedly until a valid discount tier ('A', 'B', or 'C') is entered.
    /// </summary>
    /// <param name="message">The prompt message displayed to the user.</param>
    /// <returns>A validated uppercase tier character ('A', 'B', or 'C').</returns>
    static char ReadDiscountTier(string message)
    {
        char tier;

        do
        {
            tier = ReadChar(message);

            if (tier != 'A' && tier != 'B' && tier != 'C')
            {
                Console.WriteLine("Error......! Please choose a valid tier (A, B, or C).");
            }
        } while (tier != 'A' && tier != 'B' && tier != 'C');

        return tier;
    }

    /// <summary>
    /// Determines the discount rate corresponding to the specified discount tier using a switch statement.
    /// </summary>
    /// <param name="tier">The validated discount tier character ('A', 'B', or 'C').</param>
    /// <returns>The discount percentage as a decimal value (e.g., 0.20 for 20%).</returns>
    static double GetDiscountRate(char tier)
    {
        switch (tier)
        {
            case 'A':
                return 0.20;
            case 'B':
                return 0.10;
            case 'C':
            default:
                return 0.0;
        }
    }

    /// <summary>
    /// Parses each product string, applies the discount rate, prints formatted item lines using string.Concat,
    /// and displays the total invoice amount alongside highest and lowest discounted prices in a structured table.
    /// </summary>
    /// <param name="products">The array of product strings formatted as "Name:Price".</param>
    /// <param name="tier">The selected discount tier character.</param>
    /// <param name="discountRate">The decimal discount rate to apply.</param>
    static void ProcessAndPrintInvoice(string[] products, char tier, double discountRate)
    {
        double totalInvoice = 0;
        double highestPrice = double.MinValue;
        double lowestPrice = double.MaxValue;

        Console.WriteLine("\n======================================================");
        Console.WriteLine("{0,-20} | {1} ({2:0}%)", "Discount Tier", tier, discountRate * 100);
        Console.WriteLine("======================================================");
        Console.WriteLine("{0,-20} | {1,-15}", "Product", "Final Price");
        Console.WriteLine("------------------------------------------------------");

        foreach (string item in products)
        {
            int colonIndex = item.IndexOf(":");
            string productName = item.Substring(0, colonIndex);
            double originalPrice = double.Parse(item.Substring(colonIndex + 1));

            double finalPrice = originalPrice * (1 - discountRate);

            totalInvoice += finalPrice;
            highestPrice = Math.Max(highestPrice, finalPrice);
            lowestPrice = Math.Min(lowestPrice, finalPrice);

            string formattedLine = string.Concat(
                string.Format("{0,-20}", productName),
                " | ",
                string.Format("{0,-15:0.##}", finalPrice)
            );
            Console.WriteLine(formattedLine);
        }

        Console.WriteLine("======================================================");
        Console.WriteLine("{0,-20} | {1,-15:0.##}", "Total Invoice", totalInvoice);
        Console.WriteLine("{0,-20} | {1,-15:0.##}", "Highest Price", highestPrice);
        Console.WriteLine("{0,-20} | {1,-15:0.##}", "Lowest Price", lowestPrice);
        Console.WriteLine("======================================================");
    }


    static void Main(string[] args)
    {
        string[] products = { "Mouse:25", "Keyboard:60", "Monitor:210", "Cable:10", "Headset:45" };

        PrintWelcomeMessage();
        char selectedTier = ReadDiscountTier("Please enter Discount Tier [A, B, C]: ");
        double discountRate = GetDiscountRate(selectedTier);

        ProcessAndPrintInvoice(products, selectedTier, discountRate);
    }
}
