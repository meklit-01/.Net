namespace AddisEats.Catalog;

public class AmountValidator
{
    public void Validate(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException(
                "Amount must be greater than zero.");
        }

        Console.WriteLine("Amount is valid.");
    }
}