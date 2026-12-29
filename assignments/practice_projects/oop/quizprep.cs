using System;
using System.IO;

public class InvalidEmployeeDataException : Exception
{
    public string offendingData;
    public int offendingLineNumber;

    public InvalidEmployeeDataException(
        string offendingData,
        int offendingLineNumber,
        string message) : base(message)
    {
        this.offendingData = offendingData;
        this.offendingLineNumber = offendingLineNumber;
    }
}

public class Program
{
    public static void CalculatePay(string name, double rate, double hours, out double grossPay, ref double totalPayroll)
    {
        grossPay = rate * hours;
        totalPayroll += grossPay;
    }

    public static void Main(string[] args)
    {
    

        // Initialize these once, before processing employees.
        double totalPayroll = 0;
        int lineNumber = 0;

        Console.WriteLine($"=== Payroll Report ===");

        using (StreamReader reader = new StreamReader("employees.txt"))
        {
            // ReadLine returns null when the file ends.
            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                lineNumber++;

                // Handle errors separately for each employee.
                try
                {
                    string[] parts = line.Split(',');

                    if (parts.Length != 3)
                    {
                        throw new InvalidEmployeeDataException(
                            line,
                            lineNumber,
                            $"Expected Name,HourlyRate,HoursWorked");
                    }

                    string name = parts[0].Trim();

                    bool rateOk = double.TryParse(
                        parts[1], out double rate);

                    bool hoursOk = double.TryParse(
                        parts[2], out double hours);

                    if (!rateOk || !hoursOk)
                    {
                        throw new InvalidEmployeeDataException(
                            line,
                            lineNumber,
                            $"Could not parse rate/hours for '{name}'");
                    }

                    CalculatePay(
                        name, rate, hours,
                        out double grossPay, ref totalPayroll);

                    Console.WriteLine($"{name} | Rate: {rate:C2} | Hours: {hours:F2} | Gross: {grossPay:C2}");
                }
                catch (InvalidEmployeeDataException ex)
                {
                    Console.WriteLine($"[ERROR] Line {ex.offendingLineNumber}: {ex.Message}");
                }
            }
        }

        Console.WriteLine($"-----------------------------------------------");
        Console.WriteLine($"Total Payroll: {totalPayroll:C2}");
    }
}