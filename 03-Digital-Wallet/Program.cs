namespace _03_Digital_Wallet;

class Program
{
    static double _Balance = 1000;
    static double _MaxOperation = 0;
    static double _MinOperation = double.MaxValue;
    static bool _HasOperations = false;

    /// <summary>
    /// Displays the main interactive menu options for the digital wallet.
    /// </summary>
    static void ShowMenu()
    {
        Console.WriteLine("\n==========================================");
        Console.WriteLine("\tInteractive Digital Wallet");
        Console.WriteLine("==========================================");
        Console.WriteLine("[1] Deposit");
        Console.WriteLine("[2] Withdraw");
        Console.WriteLine("[3] Display Balance & Statistics");
        Console.WriteLine("[4] Exit");
        Console.WriteLine("==========================================");
    }

    /// <summary>
    /// Prompts the user repeatedly until a valid positive number greater than zero is entered.
    /// </summary>
    /// <param name="message">The prompt message displayed to the user.</param>
    /// <returns>A validated positive double value.</returns>
    static double ReadPositiveAmount(string message)
    {
        double amount;
        bool isValid;

        do
        {
            Console.Write(message);
            isValid = double.TryParse(Console.ReadLine(), out amount) && amount > 0;

            if (!isValid)
            {
                Console.WriteLine("Error......! Please enter a valid amount greater than 0.");
            }
        } while (!isValid);

        return amount;
    }

    /// <summary>
    /// Updates the maximum and minimum transaction amounts recorded in the session.
    /// </summary>
    /// <param name="amount">The valid transaction amount to evaluate.</param>
    static void UpdateStatus(double amount)
    {
        double absAmount = Math.Abs(amount);
        _MaxOperation = Math.Max(_MaxOperation, absAmount);
        _MinOperation = Math.Min(_MinOperation, absAmount);
        _HasOperations = true;
    }

    /// <summary>
    /// Applies a transaction amount (positive for deposit, negative for withdrawal) to the balance and updates statistics.
    /// </summary>
    /// <param name="amount">The signed transaction amount to apply.</param>
    static void ApplyTransaction(double amount)
    {
        _Balance += amount;
        UpdateStatus(amount);
    }

    /// <summary>
    /// Processes a deposit operation by adding a valid positive amount to the current balance.
    /// </summary>
    static void DepositAmount()
    {
        double Amount = ReadPositiveAmount("Please enter amount you want to deposit: ");
        ApplyTransaction(Amount);
        Console.WriteLine("Deposited: {0} (Balance: {1})", Amount, _Balance);
    }

    /// <summary>
    /// Processes a withdrawal operation if the requested amount does not exceed the current balance.
    /// </summary>
    static void WithdrawAmount()
    {
        double Amount = ReadPositiveAmount("Please enter amount you want to Withdraw: ");
        if (Amount > _Balance)
        {
            Console.WriteLine("Error......! Insufficient funds. Your current balance is " + _Balance);
        }
        else
        {
            ApplyTransaction(Amount * -1);
            Console.WriteLine("Withdrawn: {0} (Balance: {1})", Amount, _Balance);
        }
    }

    /// <summary>
    /// Displays the current wallet balance along with the maximum and minimum transaction amounts.
    /// </summary>
    static void PrintStatusResult()
    {
        Console.WriteLine("\n------------------------------------------");
        if (_HasOperations)
        {
            Console.WriteLine("Balance : {0}\nMax Op  : {1}\nMin Op  : {2}", _Balance, _MaxOperation, _MinOperation);
        }
        else
        {
            Console.WriteLine("Balance : {0}\nMax Op  : 0\nMin Op  : 0", _Balance);
        }
        Console.WriteLine("------------------------------------------");
    }

    /// <summary>
    /// Prompts the user repeatedly until a valid numeric menu choice is entered.
    /// </summary>
    /// <param name="Message">The prompt message displayed to the user.</param>
    /// <returns>A validated 16-bit integer representing the user's menu choice.</returns>
    static short ReadChoice(string Message)
    {
        short Choice = 0;
        do
        {
            Console.Write(Message);
        } while (!short.TryParse(Console.ReadLine(), out Choice));
        return Choice;
    }

    /// <summary>
    /// Pauses console execution until the user presses Enter, then clears the screen.
    /// </summary>
    static void PauseScreen()
    {
        Console.Write("Press any key to continue...");
        Console.ReadLine();
        Console.Clear();
    }

    /// <summary>
    /// Displays the exit banner when the user terminates the application.
    /// </summary>
    static void PrintEndScreen()
    {
        Console.WriteLine("\n\t=============================");
        Console.WriteLine("\t\tGoodbye!");
        Console.WriteLine("\t=============================\n");
    }

    /// <summary>
    /// Runs the main application loop, handling menu navigation and user selections.
    /// </summary>
    static void Start()
    {
        short choice = 0;
        while (choice != 4)
        {
            ShowMenu();
            choice = ReadChoice("choice here: ");

            if (choice <= 0 || choice > 4)
            {
                Console.WriteLine("Error......! Please enter a valid option [1-4].");
                PauseScreen();
                continue;
            }

            switch (choice)
            {
                case 1:
                    DepositAmount();
                    PauseScreen();
                    break;
                case 2:
                    WithdrawAmount();
                    PauseScreen();
                    break;
                case 3:
                    PrintStatusResult();
                    PauseScreen();
                    break;
                case 4:
                    PrintEndScreen();
                    break;
                default:
                    Console.WriteLine("Error......! Invalid choice. Select from 1 to 4.");
                    break;
            }
        }
    }

    static void Main(string[] args)
    {
        Start();
    }
}
