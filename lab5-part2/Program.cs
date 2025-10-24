using lab5_part2;

while (true)
{
    try
    {
        Console.Write("Enter a password (at least 8 characters): ");
        string password = Console.ReadLine();
        
        if (password.Length < 8)
        {
            throw new PasswordComplexityException();
        }
        break;
    }
    catch (PasswordComplexityException ex)
    {
        Console.WriteLine(ex.Message);
    }
}
Console.WriteLine("Valid Password Lenght");