using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetStatesForResourceCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public GetStatesForResourceCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var resourceId = BlockControlFactory.GetStringControl("Resource Id");
        resourceId.Display();
        
        var resource = await _client.GetResourceById(ResourceId.Parse( resourceId.Value));
        if (resource.IsErrorResult())
        {
            return;
        }
        
        var states = await _client.GetStatesForResourceAssociation(resource.Value.Uid);
        if (states.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine($"States for resource [{resource.Value.Id}]:");
        foreach (var state in states.Value)
        {
            Console.WriteLine($"- {state.Id}: {state.Name}");
        }
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        
        
    }
}