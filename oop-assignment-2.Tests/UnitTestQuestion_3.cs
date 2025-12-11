using Xunit;
using System.Collections.Generic;
using oop_assignment_2_2025_71739.Models;
using System.IO;
using System;

namespace oop_assignment_2.Tests
{
    public class UnitTestQuestion_3
    {
        [Fact]
        public void AnalyzeProducts_HandlesEmptyRatings()
        {
            var products = new List<(string, List<int>)>
            {
                ("EmptyProduct", new List<int>())
            };
            
            var exception = Record.Exception(() => ExamQuestion_3.AnalyzeProducts(products));
            Xunit.Assert.Null(exception);
        }
    }
}