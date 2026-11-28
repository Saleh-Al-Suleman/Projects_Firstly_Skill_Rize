namespace _05_Array_Right_Rotation;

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
    /// Prompts the user repeatedly until a valid non-negative integer is entered for rotation steps.
    /// </summary>
    /// <param name="Message">The prompt message displayed to the user.</param>
    /// <returns>A validated non-negative 32-bit integer.</returns>
    static int ReadPositiveNumber(string Message)
    {
        int number;
        do
        {
            number = ReadNumber(Message);
            if (number < 0)
            {
                Console.WriteLine("Error......! Please enter a positive integer number.");
            }
        } while (number < 0);

        return number;
    }

    /// <summary>
    /// Populates the specified integer array with validated numbers entered by the user.
    /// </summary>
    /// <param name="ArrayNumbers">The 1D integer array to fill.</param>
    static void FillArrayWithNumbers(int[] ArrayNumbers)
    {
        for (int i = 0; i < ArrayNumbers.Length; i++)
        {
            ArrayNumbers[i] = ReadNumber("Please enter a number [" + (i + 1) + "]: ");
        }
    }

    /// <summary>
    /// Iterates through the integer array using a foreach loop and prints its elements.
    /// </summary>
    /// <param name="Array">The integer array to display.</param>
    static void PrintArrayElements(int[] Array)
    {
        Console.WriteLine("Array Elements: ");
        foreach (int number in Array)
        {
            Console.Write(number + " ");
        }
    }
    
    /// <summary>
    /// Rotates the elements of the given array to the right by a specified number of steps in-place.
    /// </summary>
    /// <param name="array">The 1D integer array to rotate.</param>
    /// <param name="numRotation">The number of right-shift steps to perform.</param>
    static void RightRotation(int[] array,int numRotation)
    {
        if (array.Length <= 1) 
            return;

        numRotation = numRotation % array.Length;

        while (numRotation > 0)
        {
            int temp = array[array.Length - 1];

            for (int i = array.Length - 1; i > 0; i--)
            {
                array[i] = array[i - 1];
            }

            array[0] = temp;
            numRotation--;
        }
    }

    /// <summary>
    /// Displays the welcome header banner for the array rotation application.
    /// </summary>
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("===========================================");
        Console.WriteLine("   Welcome to Rotation Array elements");
        Console.WriteLine("===========================================");
    }


    static void Main(string[] args)
    {
        PrintWelcomeMessage();
        int[] arrayNumbers = new int[6];
        FillArrayWithNumbers(ArrayNumbers: arrayNumbers);
        Console.WriteLine("===========================================");
        Console.WriteLine("After Filling: ");
        PrintArrayElements(arrayNumbers);
        Console.WriteLine("\n===========================================");
        
        int NumRotation = ReadPositiveNumber("\nPlease enter number rotation: ");

        RightRotation(array: arrayNumbers, numRotation: NumRotation);
        Console.WriteLine("===========================================");
        Console.WriteLine("After Rotation: ");
        PrintArrayElements(arrayNumbers);
        Console.WriteLine("\n===========================================");
    }
}
