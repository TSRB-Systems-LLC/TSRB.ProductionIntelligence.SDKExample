using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetOperatorsCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public GetOperatorsCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var operators = await _client.GetOperators();
        if (operators.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine("Operators:");
        foreach (var operationStandard in operators.Value)
        {
            Console.WriteLine($"- {operationStandard.Id} ({operationStandard.Name})");
        }
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}