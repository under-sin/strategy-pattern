using StrategyPattern.Contracts;

namespace StrategyPattern.Services;

public class IMCS : ITaxType
{
    public decimal Calculate(decimal amount)
    {
        return (amount * 4) / 100;
    }
}