using StrategyPattern.Contracts;
using StrategyPattern.Services;

namespace StrategyPattern;

class Program
{
    static void Main(string[] args)
    {
        var service = new TaxCalculatorService();

        var taxType = "ISS";
        var amount = 4320;

        ITaxType type = taxType switch
        {
            "ICMS" => new IMCS(),
            "ISS" => new ISS(),
            "IPI" => new IPI(),
            _ => throw new Exception("Invalid tax.")
        };

        // trocar d setTaxType por uma abordagem usando DI em um projeto web
        service.SetTaxType(type);
        var tax = service .Calculate(amount);
        
        Console.WriteLine("Tax: " + tax);
    }
}