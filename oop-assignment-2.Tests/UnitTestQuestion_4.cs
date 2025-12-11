using Xunit;
using oop_assignment_2_2025_71739.Models;

namespace oop_assignment_2.Tests
{
    public class UnitTestQuestion_4
    {
        [Fact]
        public void FormatFiveDigits_PadsCorrectly()
        {
            Xunit.Assert.Equal("00042", ExamQuestion_4.FormatFiveDigits(42));
        }

        [Fact]
        public void FormatPrice_FormatsCurrencyCorrectly()
        {
            Xunit.Assert.Equal("€1,234.50", ExamQuestion_4.FormatPrice(1234.5));
        }
    }
}