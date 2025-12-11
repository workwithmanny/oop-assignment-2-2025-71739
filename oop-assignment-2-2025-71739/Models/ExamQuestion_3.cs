using System;
using System.Collections.Generic;
using System.Linq;

namespace oop_assignment_2_2025_71739.Models
{
    public class ExamQuestion_3
    {
        public static void Run()
        {
            Console.WriteLine("\n--- Question 3 Output ---");
            var products = new List<(string Name, List<int> Ratings)>
            {
                ("Laptop", new List<int> { 5, 4, 4, 5, 3 }),
                ("Headphones", new List<int> { 4, 3, 5 }),
                ("Keyboard", new List<int> { 5, 5, 5, 4 }),
                ("Mouse", new List<int> { 3, 3, 4 }),
                ("Monitor", new List<int>()) 
            };

            AnalyzeProducts(products);
        }

        public static void AnalyzeProducts(List<(string Name, List<int> Ratings)> products)
        {
            string bestProduct = "";
            double highestAvg = -1;

            foreach (var p in products)
            {
                if (p.Ratings.Count == 0)
                {
                    Console.WriteLine($"{p.Name}: No ratings available");
                    continue;
                }

                double avg = p.Ratings.Average();
                Console.WriteLine($"{p.Name}: Average Rating = {avg:F1}");

                if (avg > highestAvg)
                {
                    highestAvg = avg;
                    bestProduct = p.Name;
                }
            }

            if (bestProduct != "")
            {
                Console.WriteLine($"The top-rated product is {bestProduct} with an average rating of {highestAvg:F1}");
            }
        }
    }
}