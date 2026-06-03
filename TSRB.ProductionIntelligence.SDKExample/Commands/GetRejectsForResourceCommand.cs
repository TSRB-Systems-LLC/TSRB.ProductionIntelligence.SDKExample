using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetRejectsForResourceCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public GetRejectsForResourceCommand(IProductionIntelligenceClient client)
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
        
        var rejects = await _client.GetRejectReasonsForResourceAssociation(resource.Value.Uid);
        if (rejects.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine($"Rejects for resource [{resource.Value.Id}]:");
        foreach (var reject in rejects.Value)
        {
            Console.WriteLine($"- {reject.Id}: {reject.Name}");
        }
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        
        
    }
}