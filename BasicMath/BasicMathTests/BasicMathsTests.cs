using Microsoft.VisualStudio.TestTools.UnitTesting;
using BasicMath;

namespace BasicMathTests
{
    [TestClass]
    public class BasicMathsTests
    {
        [DataTestMethod]
        [DataRow(1, 1, 2)] // EP: Positive numbers
        [DataRow(-1, -1, -2)] // EP: Negative numbers
        [DataRow(0, 0, 0)] // EP: Zero
        [DataRow(int.MaxValue, 1, (double)int.MaxValue + 1)] // BVA: Upper boundary
        [DataRow(int.MinValue, -1, (double)int.MinValue - 1)] // BVA: Lower boundary
        public void Test_AddMV(int a, int b, double expected)
        {
            // Arrange
            BasicMaths bm = new BasicMaths();

            // Act
            double actual = bm.Add(a, b);

            // Assert
            Assert.AreEqual(expected, actual);
        }
    }
}
