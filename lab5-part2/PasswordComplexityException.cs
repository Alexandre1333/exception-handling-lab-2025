
namespace lab5_part2
{
    internal class PasswordComplexityException : Exception
    {
        public PasswordComplexityException() : base("Password does not meet complexity requirements.")
        {
        }
    }
}
