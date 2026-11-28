namespace _04_Student_ID_Generator;

class Program
{
   
    /// <summary>
    /// Prompts the user to enter a non-empty name string.
    /// </summary>
    /// <param name="message">The prompt message displayed to the user.</param>
    /// <returns>A trimmed, non-empty string entered by the user.</returns>
    static string ReadNonEmpty(string Message)
    {
        string text = "";
        bool isNull;
        do
        {
            Console.Write(Message);
            text = Console.ReadLine();

            isNull = string.IsNullOrWhiteSpace(text);
            if (isNull) 
            {
                Console.WriteLine("Error......! Input cannot be empty.");
            }

        } while (isNull);
        return text;
    }
    
    /// <summary>
    /// Reads the first and last names separately and combines them into a single full name string.
    /// </summary>
    /// <param name="studentNumber">The sequential number of the student being entered.</param>
    /// <returns>A formatted full name string separated by a single space.</returns>
    static string ReadFullName(int studentNumber)
    {
        Console.WriteLine("\n--- Student [{0}] ---", studentNumber);
        string firstName = ReadNonEmpty("Please Enter First Name: ");
        string lastName = ReadNonEmpty("\nPlease Enter Last Name : ");

        return string.Concat(firstName, " ", lastName);
    }

    /// <summary>
    /// Populates the given array with full names entered by the user.
    /// </summary>
    /// <param name="arrayNames">The 1D string array to store student full names.</param>
    static void FillArrayNames(string[] arrayNames)
    {
        for (short i = 0; i < arrayNames.Length; i++)
        {
            arrayNames[i] = ReadFullName(i + 1);
        }
    }
   
    /// <summary>
    /// Generates unique student IDs in the format 'LastName_First3Chars' from the full names array.
    /// </summary>
    /// <param name="arrayIDs">The target 1D string array to store generated IDs.</param>
    /// <param name="arrayNames">The source 1D string array containing full names.</param>
    static void FillArrayID(string[] arrayIDs, string[] arrayNames)
    {
        for (short i = 0; i < arrayIDs.Length; i++)
        {
            int spaceIndex = arrayNames[i].IndexOf(' ');

            string FirsName = arrayNames[i].Substring(0, spaceIndex);
            string LastName = arrayNames[i].Substring(spaceIndex + 1);

            int preLength = Math.Min(3, FirsName.Length);

            string First3Chars = FirsName.Substring(0, preLength);

            arrayIDs[i] = string.Concat(LastName, "_", First3Chars);
        }
    }

    /// <summary>
    /// Prints a formatted comparison table of full names alongside their generated IDs.
    /// </summary>
    /// <param name="arrayIds">The array containing generated student IDs.</param>
    /// <param name="arrayNames">The array containing student full names.</param>
    static void PrintDetails(string[] arrayIds, string[] arrayNames)
    {
        Console.WriteLine("==============================================");
        Console.WriteLine("{0,-20}|{1,-15}", "Full Name", "ID");
        Console.WriteLine("==============================================");
        for (short i = 0; i < arrayIds.Length; i++)
        {
            Console.WriteLine("{0,-20}|{1,-15}", arrayNames[i], arrayIds[i]);
        }
        Console.WriteLine("==============================================");
    }

    static void Main(string[] args)
    {
        string[] ArrayName = new string[4];
        string[] ArrayID = new string[ArrayName.Length];

        FillArrayNames(ArrayName);
        FillArrayID(ArrayID, ArrayName);

        Console.WriteLine("\nDetails:");
        PrintDetails(arrayIds: ArrayID, arrayNames: ArrayName);

    }
}
