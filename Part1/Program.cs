using System.Diagnostics;

EventLog eventLog = new EventLog("Application");
eventLog.Source = "Application";

while (true)
{
    bool hasCaughtFormatException = false;
    bool hasCaughtDivideByZeroException = false;
    try
    {
        
        Console.WriteLine("Enter the first number");
        string firstInput = Console.ReadLine();

        if (!Double.TryParse(firstInput, out double firstNumber))
        {
            throw new FormatException();
        }

        Console.WriteLine("Enter the second number");
        string secondInput = Console.ReadLine();

        if (!Double.TryParse(secondInput, out double secondNumber))
        {
            throw new FormatException();
        }

        else if (secondNumber == 0)
        {
            throw new DivideByZeroException();
        }

        double result = firstNumber / secondNumber;
        Console.WriteLine($"The result is: {result}");
        
        break;
    }
    catch (FormatException)
    {
        Console.WriteLine("Invalid input, please enter a valid number.");
        hasCaughtFormatException = true;
    }

    catch (DivideByZeroException)
    {
        Console.WriteLine("Cannot divide by zero, please enter a non-zero second number.");
        hasCaughtDivideByZeroException = true;
    }
    finally
    {
        if (hasCaughtFormatException)
        {
            eventLog.WriteEntry("A FormatException was caught due to invalid input.", EventLogEntryType.Warning,2001);
        }

        if (hasCaughtDivideByZeroException)
        {
            eventLog.Source = "Application";
            eventLog.WriteEntry("A DivideByZeroException was caught due to an attempt to divide by zero.", EventLogEntryType.Warning,2001);
        }

    }
}

