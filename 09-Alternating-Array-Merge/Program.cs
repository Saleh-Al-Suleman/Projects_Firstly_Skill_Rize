namespace _09_Alternating_Array_Merge;

class Program
{
    /// <summary>
    /// Prompts the user repeatedly until a valid integer is entered.
    /// </summary>
    /// <param name="message">The prompt message displayed to the user.</param>
    /// <returns>A validated 32-bit integer.</returns>
    static int ReadNumber(string message)
    {
        int number;
        bool isValid;

        do
        {
            Console.Write(message);
            isValid = int.TryParse(Console.ReadLine(), out number);

            if (!isValid)
            {
                Console.WriteLine("Error......! Please enter a valid integer number.");
            }
        } while (!isValid);

        return number;
    }

    /// <summary>
    /// Populates the specified integer array with validated numbers entered by the user.
    /// </summary>
    /// <param name="array">The 1D integer array to populate.</param>
    /// <param name="arrayName">The display name of the array (e.g., "A" or "B").</param>
    static void FillArray(int[] array, string arrayName)
    {
        Console.WriteLine("\n--- Enter Elements for Array [{0}] ---", arrayName);
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = ReadNumber("Array" + arrayName + " [" + (i + 1) + "]: ");
        }
    }

    /// <summary>
    /// Merges two equal-sized 1D arrays into a new array in alternating order (A[0], B[0], A[1], B[1], ...).
    /// </summary>
    /// <param name="arrayA">The first source integer array.</param>
    /// <param name="arrayB">The second source integer array.</param>
    /// <returns>A new 1D integer array containing interleaved elements from both source arrays.</returns>
    static int[] MergeArraysAlternating(int[] arrayA, int[] arrayB)
    {
        int[] mergedArray = new int[arrayA.Length + arrayB.Length];

        for (int i = 0; i < arrayA.Length; i++)
        {
            mergedArray[2 * i] = arrayA[i];
            mergedArray[2 * i + 1] = arrayB[i];
        }

        return mergedArray;
    }

    /// <summary>
    /// Prints the merged array elements using a foreach loop, then calculates and displays even-index and odd-index sums.
    /// </summary>
    /// <param name="mergedArray">The interleaved 1D integer array to analyze and display.</param>
    static void PrintMergedAndSums(int[] mergedArray)
    {
        Console.WriteLine("\n======================================================");
        Console.Write("Merged: ");
        foreach (int item in mergedArray)
        {
            Console.Write(item + " ");
        }

        int evenIndexSum = 0;
        int oddIndexSum = 0;

        for (int i = 0; i < mergedArray.Length; i++)
        {
            if (i % 2 == 0)
            {
                evenIndexSum += mergedArray[i];
            }
            else
            {
                oddIndexSum += mergedArray[i];
            }
        }

        Console.WriteLine("\n------------------------------------------------------");
        Console.WriteLine("Even-Index Sum: {0}\nOdd-Index Sum: {1}", evenIndexSum, oddIndexSum);
        Console.WriteLine("======================================================");
    }

    /// <summary>
    /// Displays the welcome header banner for the alternating array merge application.
    /// </summary>
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("======================================================");
        Console.WriteLine("\t  Alternating Array Merger");
        Console.WriteLine("======================================================");
    }

    static void Main(string[] args)
    {
        PrintWelcomeMessage();

        int[] arrayA = new int[4];
        int[] arrayB = new int[4];

        FillArray(arrayA, "A");
        FillArray(arrayB, "B");

        int[] arrayC = MergeArraysAlternating(arrayA, arrayB);
        PrintMergedAndSums(arrayC);
    }
}
