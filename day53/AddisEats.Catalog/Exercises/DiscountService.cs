namespace AddisEats.Catalog;

public class DiscountService
{
    public decimal Calculate(
        decimal amount,
        IDiscountPolicy policy)
    {
        return policy.Apply(amount);
    }
}