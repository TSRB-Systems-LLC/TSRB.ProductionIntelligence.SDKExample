using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetAllStatesCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public GetAllStatesCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var states = await _client.GetAllStates();
        Console.WriteLine("All States:");
        if (states.IsErrorResult())
        {
            return;
        }
        
        foreach (var reason in states.Value)
        {
            Console.WriteLine($"- {reason.Id}: {reason.Name}");
        }
        
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}