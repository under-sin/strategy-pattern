using StrategyPattern.Contracts;

namespace StrategyPattern.Services;

public class IPI : ITaxType
{
    public decimal Calculate(decimal amount)
    {
        return (amount * 15) / 100;
    }
}