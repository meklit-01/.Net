namespace AddisEats.Catalog;

public class FixedDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount)
    {
        return amount - 50;
    }
}