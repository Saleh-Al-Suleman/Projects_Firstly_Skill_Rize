using static System.Runtime.InteropServices.JavaScript.JSType;

namespace _02_Max_Adjacent_Gap;

class Program
{
    /// <summary>
    /// Prompts the user repeatedly until a valid integer is entered.
    /// </summary>
    /// <param name="Message">The prompt message displayed to the user.</param>
    /// <returns>A validated 32-bit integer.</returns>
    static int ReadNumber(string Message)
    {
        int number;
        bool isValid;

        do
        {
            Console.Write(Message);
            isValid = int.TryParse(Console.ReadLine(), out number);

            if (!isValid)
            {
                Console.WriteLine("Error......! Please enter a valid integer number.");
            }
        } while (!isValid);

        return number;
    }
    /// <summary>
    /// Populates the specified integer array with validated user inputs.
    /// </summary>
    /// <param name="Array">The target integer array to fill.</param>
    static void ReadNumberAndStoreInArray(int[] Array)
    {
        for (short i = 0; i < Array.Length; i++)
        {
            Array[i] = ReadNumber("Please enter number [" + (i + 1) + "]: ");
        }
    }
    /// <summary>
    /// Prints all elements of the given integer array formatted as a comma-separated list.
    /// </summary>
    /// <param name="Array">The integer array to display.</param>
    static void PrintElementsInArray(int[]Array)
    {
        Console.WriteLine("Elements Of Array with lengith [" + Array.Length + "]:");
        for (short i = 0; i < Array.Length; i++) 
        {
            Console.Write(Array[i] + (i < Array.Length - 1 ? ", " : ""));
        }
    }
    /// <summary>
    /// Calculates the maximum positive difference between any two adjacent elements in the array.
    /// </summary>
    /// <param name="Array">The array of integers to analyze.</param>
    /// <returns>The largest positive gap found between consecutive elements.</returns>
    static int FindMaxAdjacentGap(int[] Array)
    {
        int maxGap = 0;

        for (int i = 0; i < Array.Length - 1; i++)
        {
            int currentMax = Math.Max(Array[i], Array[i + 1]);
            int currentMin = Math.Min(Array[i], Array[i + 1]);
            int currentGap = currentMax - currentMin;

            maxGap = Math.Max(maxGap, currentGap);
        }
        return maxGap;
    }

    /// <summary>
    /// Displays the inputted array elements and the maximum positive difference between adjacent elements.
    /// </summary>
    /// <param name="array">The array of integers entered by the user.</param>
    /// <param name="maxGap">The calculated maximum adjacent gap.</param>
    static void PrintResult(int[] array, int maxGap)
    {
        Console.WriteLine("\n==========================================");
        Console.WriteLine("Result Summary");
        Console.WriteLine("==========================================");

        PrintElementsInArray(array);

        Console.WriteLine("\n\nMax Adjacent Gap: " + maxGap);
        Console.WriteLine("==========================================");
    }
    static void Main(string[] args)
    {
        int[] array = new int[6];
        ReadNumberAndStoreInArray(array);
        PrintResult(array, FindMaxAdjacentGap(Array:array));
    }
}
