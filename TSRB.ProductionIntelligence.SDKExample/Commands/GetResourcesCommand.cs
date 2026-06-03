using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetResourcesCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public GetResourcesCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var resources = await _client.GetResources();
        if (resources.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine("Resources:");
        foreach (var resource in resources.Value)
        {
            Console.WriteLine($"- {resource.Id} ({resource.Name})");
        }
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}