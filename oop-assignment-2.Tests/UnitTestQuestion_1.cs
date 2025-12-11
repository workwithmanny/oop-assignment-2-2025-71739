using Xunit;
using oop_assignment_2_2025_71739.Models;

namespace oop_assignment_2.Tests
{
    public class UnitTestQuestion_1
    {
        [NUnit.Framework.Theory]
        [InlineData("0831234567")]
        [InlineData("0859876543")]
        [InlineData("0891122334")]
        public void ValidateIrishMobile_Valid_ReturnsTrue(string number)
        {
            Xunit.Assert.True(ExamQuestion_1.ValidateIrishMobile(number));
        }

        [NUnit.Framework.Theory]
        [InlineData("0812345678")]
        [InlineData("083 1234567")]
        [InlineData("08312345678")]
        public void ValidateIrishMobile_Invalid_ReturnsFalse(string number)
        {
            Xunit.Assert.False(ExamQuestion_1.ValidateIrishMobile(number));
        }

        [Fact]
        public void CalculateDiscount_Gold_Returns20Percent()
        {
            Xunit.Assert.Equal(20, ExamQuestion_1.CalculateDiscount("Gold", 100));
        }
    }
}   