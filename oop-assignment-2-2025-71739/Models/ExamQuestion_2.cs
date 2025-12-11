using System;

namespace oop_assignment_2_2025_71739.Models
{
    public class ExamQuestion_2
    {
        public static string DivideIntegers(int a, int b)
        {
            try
            {
                return (a / b).ToString();
            }
            catch (DivideByZeroException)
            {
                return "Cannot divide by zero.";
            }
        }

        public static string ParseStringToInt(string input)
        {
            try
            {
                int result = int.Parse(input);
                return result.ToString();
            }
            catch (FormatException)
            {
                return "Invalid number entered.";
            }
        }

        public static string RegisterUser(int age)
        {
            try
            {
                if (age < 18)
                {
                    throw new ArgumentOutOfRangeException();
                }
                return "Registration successful.";
            }
            catch (ArgumentOutOfRangeException)
            {
                return "User must be at least 18 to register.";
            }
        }

        public static void Run()
        {
            Console.WriteLine("\n--- Question 2 Output ---");
            Console.WriteLine(DivideIntegers(10, 0));
            Console.WriteLine(ParseStringToInt("abc"));
            Console.WriteLine(RegisterUser(15));
        }
    }
}