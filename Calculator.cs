namespace Regression.Tests;

public static class Calculator
{
    public static int CalculateDiscount(int price, int discount)
    {
        return price - (price * discount / 100);
    }

    public static int CalculateOrderTotal(int price, int quantity)
    {
        return price * quantity;
    }
}
