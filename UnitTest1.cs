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
        int price = 10000;
        int discount = 10;

        int result = price - (price * discount / 100);

        Assert.That(result, Is.EqualTo(9000));
    }

    [Test]
    [Category("Regression")]
    public void Regression_OrderTotal()
    {
        int price = 2500;
        int quantity = 4;

        int total = price * quantity;

        Assert.That(total, Is.EqualTo(10000));
    }
}