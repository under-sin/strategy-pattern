using StrategyPattern.Contracts;

namespace StrategyPattern.Services;

public class TaxCalculatorService
{
    private ITaxType _taxType;
    
    public decimal Calculate(decimal amount) => _taxType.Calculate(amount);
    
    // define qual implementação do strategy vai ser definida
    public void SetTaxType(ITaxType taxType)
    {
        _taxType = taxType;
    }
}