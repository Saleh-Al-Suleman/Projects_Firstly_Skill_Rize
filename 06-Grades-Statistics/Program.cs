namespace _06_Grades_Statistics;

class Program
{
    /// <summary>
    /// Prompts the user repeatedly until a valid integer grade between 0 and 100 is entered.
    /// </summary>
    /// <param name="message">The prompt message displayed to the user.</param>
    /// <returns>A validated integer grade within the range [0-100].</returns>
    static int ReadGrade(string message)
    {
        int score;
        bool isValid;

        do
        {
            Console.Write(message);
            isValid = (int.TryParse(Console.ReadLine(), out score) && (score >= 0 && score <= 100));

            if (!isValid)
            {
                Console.WriteLine("Error......! Please enter a valid grade between 0 and 100.");
            }
        } while (!isValid);

        return score;
    }

    /// <summary>
    /// Populates the specified array with validated student grades entered by the user.
    /// </summary>
    /// <param name="grades">The 1D integer array to store student grades.</param>
    static void FillGradesArray(int[] grades)
    {
        for (int i = 0; i < grades.Length; i++)
        {
            grades[i] = ReadGrade("Please enter grade for Student [" + (i + 1) + "]: ");
        }
    }

    /// <summary>
    /// Prints the formatted statistical report of student grade categories, extremes, and passing average.
    /// </summary>
    /// <param name="excellentCount">Number of students with an Excellent grade (90-100).</param>
    /// <param name="vGoodCount">Number of students with a Very Good grade (80-89).</param>
    /// <param name="goodCount">Number of students with a Good grade (70-79).</param>
    /// <param name="passCount">Number of students with a Pass grade (60-69).</param>
    /// <param name="failCount">Number of students with a Fail grade (below 60).</param>
    /// <param name="maxGrade">The highest grade recorded in the class.</param>
    /// <param name="minGrade">The lowest grade recorded in the class.</param>
    /// <param name="passingAvg">The calculated average grade of passing students.</param>
    static void PrintStatisticsReport(
        int excellentCount, int vGoodCount, int goodCount, int passCount, int failCount,
        int maxGrade, int minGrade, double passingAvg)
    {
        Console.WriteLine("\n=======================================================");
        Console.WriteLine("                Class Grades Statistics");
        Console.WriteLine("=======================================================");
        Console.WriteLine("{0,-15} | {1,-10}", "Grade Category", "Count");
        Console.WriteLine("-------------------------------------------------------");
        Console.WriteLine("{0,-15} | {1,-10}", "Excellent", excellentCount);
        Console.WriteLine("{0,-15} | {1,-10}", "V.Good", vGoodCount);
        Console.WriteLine("{0,-15} | {1,-10}", "Good", goodCount);
        Console.WriteLine("{0,-15} | {1,-10}", "Pass", passCount);
        Console.WriteLine("{0,-15} | {1,-10}", "Fail", failCount);
        Console.WriteLine("=======================================================");
        Console.WriteLine("{0,-15} | {1,-10}", "Highest Score", maxGrade);
        Console.WriteLine("{0,-15} | {1,-10}", "Lowest Score", minGrade);
        Console.WriteLine("{0,-15} | {1,-10:0.##}", "Passing Avg", passingAvg);
        Console.WriteLine("=======================================================");
    }

    /// <summary>
    /// Analyzes the student grades using a foreach loop and integer-division switch,
    /// calculates grade counts, highest/lowest scores, and passing average, then triggers report printing.
    /// </summary>
    /// <param name="grades">The 1D integer array containing student grades.</param>
    static void AnalyzeGrades(int[] grades)
    {
        int excellentCount = 0, vGoodCount = 0, goodCount = 0, passCount = 0, failCount = 0;
        int maxGrade = int.MinValue;
        int minGrade = int.MaxValue;
        int passingSum = 0;
        int passingStudentsCount = 0;

        foreach (int score in grades)
        {
            switch (score / 10)
            {
                case 10:
                case 9:
                    excellentCount++;
                    break;
                case 8:
                    vGoodCount++;
                    break;
                case 7:
                    goodCount++;
                    break;
                case 6:
                    passCount++;
                    break;
                default:
                    failCount++;
                    break;
            }

            maxGrade = Math.Max(maxGrade, score);
            minGrade = Math.Min(minGrade, score);

            if (score >= 60)
            {
                passingSum += score;
                passingStudentsCount++;
            }
        }

        double passingAvg = passingStudentsCount > 0 ? (double)passingSum / passingStudentsCount : 0;

        PrintStatisticsReport(
            excellentCount, vGoodCount, goodCount, passCount, failCount,
            maxGrade, minGrade, passingAvg);
    }

    /// <summary>
    /// Displays the welcome header banner for the class grades statistics application.
    /// </summary>
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("=======================================================");
        Console.WriteLine("         Class Grades & Statistics Analyzer");
        Console.WriteLine("=======================================================");
    }

    static void Main(string[] args)
    {
        PrintWelcomeMessage();

        int[] grades = new int[8];
        FillGradesArray(grades);
        AnalyzeGrades(grades);
    }
}
