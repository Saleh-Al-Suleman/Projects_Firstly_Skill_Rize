using System;
using System.Reflection.PortableExecutable;

namespace _01_Email_Parser
{
    public class Program
    {
        /// <summary>
        /// Displays the welcome header banner for the Email Parser application.
        /// </summary>
        static void PrintMessageWelcome()
        {
            Console.WriteLine("\n\t===============================================");
            Console.WriteLine("\t\t\tEmail Parser");
            Console.WriteLine("\t===============================================");
        }

        /// <summary>
        /// Validates whether the provided email contains a username, an '@' symbol, 
        /// and a domain followed by a '.' separator.
        /// </summary>
        /// <param name="email">The email string to validate.</param>
        /// <returns>True if the email format is valid; otherwise, false.</returns>
        static bool CheckIsEmailContainPunc(string email)
        {
            int atIndex = email.IndexOf('@');
            return (atIndex > 0) && (email.IndexOf('.', atIndex + 2) != -1);
        }

        /// <summary>
        /// Prompts the user to enter an email address repeatedly until a valid format is provided.
        /// </summary>
        /// <param name="Message">The prompt message displayed to the user.</param>
        /// <returns>A validated email string.</returns>
        static string ReadEmail(string Message)
        {
            string Email;
            bool isInvalid;
            do
            {
                Console.Write(Message);
                Email = Console.ReadLine();
                isInvalid = !CheckIsEmailContainPunc(email: Email);
                if (isInvalid || Email.Length == 0) 
                {
                    Console.WriteLine("Error.....! Please enter the Right Email for example [test@tech.edu]");
                }
            } while (isInvalid);

            return Email;
        }

        /// <summary>
        /// Parses a valid email address and prints its extracted username, domain, and extension.
        /// </summary>
        /// <param name="Email">The validated email string to parse.</param>
        static void PrintPartsOfEmail(string Email)
        {
            int _Atindex = Email.IndexOf('@');
            int _Dotindex = Email.IndexOf('.', _Atindex);
            Console.WriteLine("The Email Inputted: " + Email);
            Console.WriteLine("\n------------------------\n" + "Parts Of Email" + "\n------------------------");
            Console.WriteLine("User   : " + Email.Substring(0,_Atindex));
            Console.WriteLine("Domain : " + Email.Substring(_Atindex + 1, _Dotindex - _Atindex - 1));
            Console.WriteLine("Ext    : " + Email.Substring(_Dotindex + 1));
            Console.WriteLine("------------------------");
        }
        static void Main(string[] args)
        {
            PrintMessageWelcome();
            PrintPartsOfEmail(ReadEmail("Please enter Your Email: "));
        }
    }
}
