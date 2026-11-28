namespace _08_Word_Occurrence_Counter;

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
    /// Counts how many times a target word appears within a sentence using iterative IndexOf and Substring slicing.
    /// </summary>
    /// <param name="Sentence">The full text sentence to search within.</param>
    /// <param name="Word">The target word to count.</param>
    /// <returns>The total number of occurrences found.</returns>
    static short CountRepeatTheWord(string Sentence, string Word)
    {
        short counter = 0;
        int index = Sentence.IndexOf(Word);

        while (index != -1)
        {
            counter++;
            Sentence = Sentence.Substring(index + Word.Length);
            index = Sentence.IndexOf(Word);
        }

        return counter;
    }


    /// <summary>
    /// Displays the welcome header banner for the password validation application.
    /// </summary>
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("==============================================");
        Console.WriteLine("\tWord-Occurrence-Counter");
        Console.WriteLine("==============================================");
    }

    /// <summary>
    /// Prints the occurrence count if found, or "Not Found" if the word does not appear in the sentence.
    /// </summary>
    /// <param name="count">The number of word occurrences found.</param>
    static void PrintResult(short count)
    {
        Console.WriteLine("==============================================");
        if (count > 0)
        {
            Console.WriteLine("Occurrences: " + count);
        }
        else
        {
            Console.WriteLine("Not Found");
        }
        Console.WriteLine("==============================================");
    }

    static void Main(string[] args)
    {
        PrintWelcomeMessage();
        string Sentence = ReadNonEmpty("Please enter your sentence: ");
        string Word = ReadNonEmpty("Please enter word to count occurrences: ");

        short count = CountRepeatTheWord(Sentence, Word);
        PrintResult(count);
    }
}
