using System;
using Xunit;
using devopsmvc25.Models;

namespace devopsmvc25.tests
{
    public class UnitTest_Calculator
    {

        private double valueOne = 10;

        private double valueTwo = 4;

        private double knownTotal = 14;


        public UnitTest_Calculator()
        { }

        [Fact]
        public void TestCalculator()
        {
            Calculation calc = new Calculation();
            var totalValue = calc.addTwoValues(valueOne, valueTwo);
            Assert.Equal(knownTotal,totalValue);
        }
    }
}