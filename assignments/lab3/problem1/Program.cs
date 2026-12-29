using System.Globalization;

namespace Problem1;

/// <summary>
/// Represents an employee payroll row that cannot be parsed.
/// </summary>
public class InvalidEmployeeDataException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidEmployeeDataException"/> class.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="lineNumber">The line number in the source file.</param>
    /// <param name="offendingText">The invalid text that caused the exception.</param>
    public InvalidEmployeeDataException(string message, int lineNumber, string offendingText)
        : base(message)
    {
        LineNumber = lineNumber;
        OffendingText = offendingText;
    }

    /// <summary>
    /// Gets the file line number associated with the invalid data.
    /// </summary>
    public int LineNumber { get; }

    /// <summary>
    /// Gets the text that caused the parsing failure.
    /// </summary>
    public string OffendingText { get; }
}

/// <summary>
/// Provides payroll processing logic for employee records.
/// </summary>
public static class PayrollProcessor
{
    /// <summary>
    /// Locates the input file in the project or build output directory.
    /// </summary>
    /// <returns>The full path to the employee input file.</returns>
    public static string ResolveInputPath()
    {
        string[] candidatePaths =
        {
            Path.Combine(AppContext.BaseDirectory, "employees.txt"),
            Path.Combine(Directory.GetCurrentDirectory(), "employees.txt"),
            Path.Combine(Directory.GetParent(AppContext.BaseDirectory)?.FullName ?? string.Empty, "employees.txt")
        };

        foreach (string path in candidatePaths)
        {
            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                return path;
            }
        }

        return Path.Combine(AppContext.BaseDirectory, "employees.txt");
    }

    /// <summary>
    /// Calculates the gross pay and accumulates the total payroll for all employees.
    /// </summary>
    /// <param name="name">The employee name.</param>
    /// <param name="rate">The hourly pay rate.</param>
    /// <param name="hours">The number of hours worked.</param>
    /// <param name="grossPay">The employee's gross pay output.</param>
    /// <param name="totalPayroll">The running total payroll value passed by reference.</param>
    public static void CalculatePay(string name, double rate, double hours, out double grossPay, ref double totalPayroll)
    {
        grossPay = rate * hours;
        totalPayroll += grossPay;
    }

    /// <summary>
    /// Reads employee employee data from the <c>employees.txt</c> file and prints a payroll report.
    /// </summary>
    public static void Main()
    {
        var culture = CultureInfo.GetCultureInfo("en-US");
        double totalPayroll = 0.0;

        Console.WriteLine("=== Payroll Report ===");

        string inputPath = ResolveInputPath();
        if (!File.Exists(inputPath))
        {
            Console.WriteLine("[ERROR] employees.txt not found.");
            return;
        }

        using var reader = new StreamReader(inputPath);

        string? line;
        int lineNumber = 0;

        while ((line = reader.ReadLine()) is not null)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] parts = line.Split(',');
            if (parts.Length != 3)
            {
                throw new InvalidEmployeeDataException("Invalid employee data format.", lineNumber, line);
            }

            string employeeName = parts[0].Trim();
            double rate;
            double hours;

            if (!double.TryParse(parts[1], NumberStyles.Float, culture, out rate) ||
                !double.TryParse(parts[2], NumberStyles.Float, culture, out hours))
            {
                try
                {
                    throw new InvalidEmployeeDataException(
                        "Could not parse rate/hours.",
                        lineNumber,
                        line);
                }
                catch (InvalidEmployeeDataException ex)
                {
                    Console.WriteLine($"[ERROR] Line {ex.LineNumber}: Could not parse rate/hours for '{employeeName}'");
                    continue;
                }
            }

            double grossPay;
            CalculatePay(employeeName, rate, hours, out grossPay, ref totalPayroll);

            Console.WriteLine(employeeName);
            Console.WriteLine($"| Rate: {rate.ToString("C2", culture)} | Hours: {hours.ToString("F2", culture)} | Gross: {grossPay.ToString("C2", culture)}");
        }

        Console.WriteLine("-----------------------------------------------");
        Console.WriteLine($"Total Payroll: {totalPayroll.ToString("C2", culture)}");
    }
}
