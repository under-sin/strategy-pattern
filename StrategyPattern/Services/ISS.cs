using StrategyPattern.Contracts;

namespace StrategyPattern.Services;

public class ISS : ITaxType
{
    public decimal Calculate(decimal amount)
    {
        return (amount * 11) / 100;
    }
}