namespace StrategyPattern.Contracts;

public interface ITaxType
{
    decimal Calculate(decimal amount);
}