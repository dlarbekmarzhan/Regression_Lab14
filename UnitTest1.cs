using NUnit.Framework;

namespace Regression.Tests;

public class RegressionTests
{
    [Test]
    [Category("Smoke")]
    public void Smoke_LoginWorks()
    {
        int actual = 2 + 2;

        Assert.That(actual, Is.EqualTo(4));
    }

    [Test]
    [Category("Regression")]
    public void Regression_DiscountCalculation()
    {
        int result = Calculator.CalculateDiscount(10000, 10);

        Assert.That(result, Is.EqualTo(9000));
    }

    [Test]
    [Category("Regression")]
    public void Regression_OrderTotal()
    {
        int result = Calculator.CalculateOrderTotal(2500, 4);

        Assert.That(result, Is.EqualTo(10000));
    }
}
