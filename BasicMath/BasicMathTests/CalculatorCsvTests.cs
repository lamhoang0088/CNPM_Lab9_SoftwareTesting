using CsvHelper;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Xunit;
using BasicMath;

namespace BasicMathTests
{
    public class CalculatorCsvTests
    {
        // Method to read test data from a CSV file
        public static IEnumerable<object[]> GetTestData(string fileName)
        {
            using (var reader = new StreamReader(fileName))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                foreach (var record in csv.GetRecords<TestData>())
                {
                    yield return new object[] { record.A, record.B, record.Expected };
                }
            }
        }

        // Test method for Add operation using CSV data
        [Theory]
        [MemberData(nameof(GetTestData), parameters: "add_testdata.csv")]
        public void Add_CsvData_ReturnsCorrectSum(double a, double b, double expected)
        {
            var calculator = new BasicMaths(); // Sử dụng BasicMaths thay vì Calculator
            double result = calculator.Add(a, b);
            Xunit.Assert.Equal(expected, result);
        }

        // Test method for Subtract operation using CSV data
        [Theory]
        [MemberData(nameof(GetTestData), parameters: "subtract_testdata.csv")]
        public void Subtract_CsvData_ReturnsCorrectDifference(double a, double b, double expected)
        {
            var calculator = new BasicMaths();
            double result = calculator.Subtract(a, b);
            Xunit.Assert.Equal(expected, result);
        }

        // Test method for Multiply operation using CSV data
        [Theory]
        [MemberData(nameof(GetTestData), parameters: "multiply_testdata.csv")]
        public void Multiply_CsvData_ReturnsCorrectProduct(double a, double b, double expected)
        {
            var calculator = new BasicMaths();
            double result = calculator.Multiply(a, b);
            Xunit.Assert.Equal(expected, result);
        }

        // Test method for Divide operation using CSV data
        [Theory]
        [MemberData(nameof(GetTestData), parameters: "divide_testdata.csv")]
        public void Divide_CsvData_ReturnsCorrectQuotient(double a, double b, double expected)
        {
            var calculator = new BasicMaths();
            double result = calculator.Divide(a, b);
            Xunit.Assert.Equal(expected, result);
        }

        // Class to represent the test data structure
        public class TestData
        {
            public double A { get; set; }
            public double B { get; set; }
            public double Expected { get; set; }
        }
    }
}