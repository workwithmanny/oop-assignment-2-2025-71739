using Xunit;
using oop_assignment_2_2025_71739.Models;

namespace oop_assignment_2.Tests
{
    public class UnitTestQuestion_2
    {
        [Fact]
        public void DivideIntegers_Zero_ReturnsError()
        {
            Xunit.Assert.Equal("Cannot divide by zero.", ExamQuestion_2.DivideIntegers(10, 0));
        }

        [Fact]
        public void ParseStringToInt_Invalid_ReturnsError()
        {
            Xunit.Assert.Equal("Invalid number entered.", ExamQuestion_2.ParseStringToInt("abc"));
        }

        [Fact]
        public void RegisterUser_Under18_ReturnsError()
        {
            Xunit.Assert.Equal("User must be at least 18 to register.", ExamQuestion_2.RegisterUser(15));
        }

        [Fact]
        public void RegisterUser_Over18_ReturnsSuccess()
        {
            Xunit.Assert.Equal("Registration successful.", ExamQuestion_2.RegisterUser(25));
        }
    }
}