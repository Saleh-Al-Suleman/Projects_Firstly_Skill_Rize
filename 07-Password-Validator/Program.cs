namespace _07_Password_Validator;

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
    /// Validates the password against length, required special character (@ or #), and no-space rules.
    /// </summary>
    /// <param name="password">The password string entered by the user.</param>
    /// <param name="errorMessage">Outputs the specific validation error if the password is invalid.</param>
    /// <returns>True if all password criteria are met; otherwise, false.</returns>
    static bool IsTruePassword(string password, out string errorMessage)
    {
        if (password.Length < 8)
        {
            errorMessage = "Invalid: password must be at least 8 characters long.";
            return false;
        }

        if (password.IndexOf('#') < 0 && password.IndexOf('@') < 0)
        {
            errorMessage = "Invalid: must contain '@' or '#'.";
            return false;
        }

        if (password.IndexOf(' ') >= 0)
        {
            errorMessage = "Invalid: must not contain spaces.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    /// <summary>
    /// Displays the welcome header banner for the password validation application.
    /// </summary>
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("==============================================");
        Console.WriteLine("\tPassword Validator");
        Console.WriteLine("==============================================");
    }

    /// <summary>
    /// Manages the 3-attempt password validation loop and prints acceptance or account lock status.
    /// </summary>
    static void RunPasswordValidator()
    {
        short attemptsLeft = 3;
        bool isAccepted = false;

        while (attemptsLeft > 0)
        {
            attemptsLeft--;
            string password = ReadNonEmpty("Please enter your Password: ");

            if (IsTruePassword(password, out string errorMessage))
            {
                isAccepted = true;
                Console.WriteLine("\nPassword Accepted");
                Console.WriteLine("Your Entered Password: " + password);
                break;
            }
            else
            {
                Console.WriteLine("\n" + errorMessage + " (" + attemptsLeft + " left)\n");
            }
        }

        if (!isAccepted)
        {
            Console.WriteLine("Account Locked");
        }
    }
    static void Main(string[] args)
    {
        PrintWelcomeMessage();
        RunPasswordValidator();
    }
}
