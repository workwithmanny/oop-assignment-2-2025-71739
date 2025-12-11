using System;
using System.Globalization;

namespace oop_assignment_2_2025_71739.Models
{
    public class ExamQuestion_4
    {
        public static string FormatFiveDigits(int number)
        {
            return number.ToString("D5");
        }

        public static string FormatPrice(double price)
        {
            return price.ToString("C2", CultureInfo.CreateSpecificCulture("en-IE"));
        }

        public static void Run()
        {
            Console.WriteLine("\n--- Question 4 Output ---");
            Console.WriteLine(FormatFiveDigits(42));
            Console.WriteLine(FormatPrice(1234.5));
        }
    }
}