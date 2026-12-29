using System;
using System.Collections;
using System.IO;

public class Employee
{
    public string Name { get; set; } = "";
    public decimal Salary { get; set; }
    public string Department { get; set; } = "";
    public int YearsOfExperience { get; set; }
}

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            ArrayList employees = new ArrayList();

            Console.WriteLine("EMPLOYEE MANAGEMENT SYSTEM");
            Console.WriteLine("==========================");
            Console.WriteLine("Loading employees.txt...");

            // Read one employee per line and store the objects in an ArrayList.
            using (StreamReader reader = new StreamReader("employees.txt"))
            {
                // ReadLine returns null when there are no more lines.
                string? line = reader.ReadLine();

                while (line != null)
                {
                    string[] parts = line.Split(',');

                    if (parts.Length != 4)
                    {
                        Console.WriteLine("Invalid record: " + line);
                        Console.WriteLine("Each record must contain four comma-separated values.");
                        return;
                    }

                    Employee employee = new Employee();
                    employee.Name = parts[0].Trim();
                    employee.Salary = decimal.Parse(parts[1]);
                    employee.Department = parts[2].Trim();
                    employee.YearsOfExperience = int.Parse(parts[3]);

                    employees.Add(employee);
                    line = reader.ReadLine();
                }
            }

            Console.WriteLine(employees.Count + " employee records loaded.");

            // Three Func delegates implemented with lambda expressions.
            Func<Employee, bool> salaryFilter = employee => employee.Salary > 50000m;
            Func<Employee, bool> experienceFilter = employee => employee.YearsOfExperience > 5;
            Func<Employee, string> formatEmployee = employee =>
                employee.Name + " - " + employee.Department + " Department - $" +
                employee.Salary.ToString("N2") + " - " +
                employee.YearsOfExperience + " years experience";

            // Two Action delegates implemented with lambda expressions.
            Action<Employee> displayEmployee = employee =>
                Console.WriteLine(formatEmployee(employee));

            Action<Employee> increaseSalary = employee =>
            {
                if (employee.YearsOfExperience > 5)
                {
                    employee.Salary = employee.Salary * 1.10m;
                }
            };

            Console.WriteLine("Delegates initialized successfully.");

            // First filtering scenario: salaries before any increases.
            int highSalaryCount = 0;
            Console.WriteLine();
            Console.WriteLine("HIGH SALARY EMPLOYEES BEFORE INCREASES");
            Console.WriteLine("Criteria: Salary > $50,000");

            foreach (object item in employees)
            {
                if (item is Employee)
                {
                    Employee employee = (Employee)item;

                    if (salaryFilter(employee))
                    {
                        displayEmployee(employee);
                        highSalaryCount++;
                    }
                }
            }

            Console.WriteLine("Employees matching the salary filter: " + highSalaryCount);

            // Second filtering scenario: experience, followed by one 10% increase.
            int experiencedCount = 0;
            Console.WriteLine();
            Console.WriteLine("EXPERIENCED EMPLOYEES AND 10% SALARY INCREASES");
            Console.WriteLine("Criteria: More than 5 years of experience");

            foreach (object item in employees)
            {
                if (item is Employee)
                {
                    Employee employee = (Employee)item;

                    if (experienceFilter(employee))
                    {
                        Console.WriteLine("Processing: " + employee.Name +
                            " - qualifies because of experience.");
                        Console.Write("Before: ");
                        displayEmployee(employee);

                        increaseSalary(employee);

                        Console.Write("After:  ");
                        displayEmployee(employee);
                        experiencedCount++;
                    }
                }
            }

            Console.WriteLine("Employees receiving the increase: " + experiencedCount);

            // Write only experienced employees, including their updated salaries.
            int writtenCount = 0;
            decimal processedTotalSalary = 0m;

            using (StreamWriter writer = new StreamWriter("processed_employees.txt"))
            {
                writer.WriteLine("PROCESSED EMPLOYEE REPORT");
                writer.WriteLine("=========================");
                writer.WriteLine("Criteria: More than 5 years of experience");
                writer.WriteLine("Each listed employee received one 10% salary increase.");
                writer.WriteLine();

                foreach (object item in employees)
                {
                    if (item is Employee)
                    {
                        Employee employee = (Employee)item;

                        if (experienceFilter(employee))
                        {
                            writer.WriteLine(formatEmployee(employee));
                            processedTotalSalary = processedTotalSalary + employee.Salary;
                            writtenCount++;
                        }
                    }
                }

                writer.WriteLine();
                writer.WriteLine("SALARY SUMMARY FOR LISTED EMPLOYEES");
                writer.WriteLine("Total Employees: " + writtenCount);
                writer.WriteLine("Total Salary: $" + processedTotalSalary.ToString("N2"));

                if (writtenCount > 0)
                {
                    writer.WriteLine("Average Salary: $" +
                        (processedTotalSalary / writtenCount).ToString("N2"));
                }
            }

            // Use index-based access to calculate the final summary for all employees.
            decimal totalSalary = 0m;
            decimal highestSalary = 0m;
            string highestPaidEmployee = "";
            int finalHighSalaryCount = 0;

            for (int i = 0; i < employees.Count; i++)
            {
                object? item = employees[i];

                if (item is Employee)
                {
                    Employee employee = (Employee)item;
                    totalSalary = totalSalary + employee.Salary;

                    if (i == 0 || employee.Salary > highestSalary)
                    {
                        highestSalary = employee.Salary;
                        highestPaidEmployee = employee.Name;
                    }

                    if (salaryFilter(employee))
                    {
                        finalHighSalaryCount++;
                    }
                }
            }

            Console.WriteLine();
            Console.WriteLine("PROCESSING COMPLETE - SUMMARY REPORT");
            Console.WriteLine("Total Employees Processed: " + employees.Count);
            Console.WriteLine("High Salary Employees Before Increases: " + highSalaryCount);
            Console.WriteLine("High Salary Employees After Increases: " + finalHighSalaryCount);
            Console.WriteLine("Experienced Employees (>5 years): " + experiencedCount);

            if (employees.Count > 0)
            {
                Console.WriteLine("Highest Salary: $" + highestSalary.ToString("N2") +
                    " (" + highestPaidEmployee + ")");
                Console.WriteLine("Average Salary: $" +
                    (totalSalary / employees.Count).ToString("N2"));
            }

            Console.WriteLine(writtenCount + " records written to processed_employees.txt.");
        }
        catch (Exception ex)
        {
            // Report file access errors or invalid numbers without crashing.
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}