using System;
using System.Text.RegularExpressions;

namespace oop_assignment_2_2025_71739.Models
{
    public class ExamQuestion_1
    {
        public static bool ValidateIrishMobile(string number)
        {
            string pattern = @"^(083|085|089)\d{7}$";
            return Regex.IsMatch(number, pattern);
        }

        public static double CalculateDiscount(string membership, double amount)
        {
            if (string.IsNullOrEmpty(membership)) return 0;

            return membership.ToLower() switch
            {
                "gold" => amount * 0.20,
                "silver" => amount * 0.10,
                "bronze" => amount * 0.05,
                _ => 0
            };
        }

        public static void Run()
        {
            Console.WriteLine("--- Question 1 Output ---");
            Console.WriteLine($"Validating 0831234567: {ValidateIrishMobile("0831234567")}");
            Console.WriteLine($"Discount for Gold ($100): {CalculateDiscount("Gold", 100)}");
        }
    }
}