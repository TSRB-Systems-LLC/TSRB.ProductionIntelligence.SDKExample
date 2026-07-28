using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class ChangeStateOfResourceCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public ChangeStateOfResourceCommand(IProductionIntelligenceClient client)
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
        
        var stateName = BlockControlFactory.GetStringControl("State Name");
        stateName.Display();
        var state = await _client.GetStateByName(stateName.Value);
        if (state.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine("Sending event");
        var resp = await _client.ChangeStateOfResource(resource.Value.Uid, state.Value.Id, DateTime.UtcNow);
        Console.WriteLine("Received response");
        if (resp.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine("Received response");
        
        Console.WriteLine(JsonUtils.Serialize(resp.Value, true));
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}