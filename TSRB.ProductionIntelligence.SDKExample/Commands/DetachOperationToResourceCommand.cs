using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class DetachOperationToResourceCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public DetachOperationToResourceCommand(IProductionIntelligenceClient client)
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
        
        var operationName = BlockControlFactory.GetStringControl("Operation Name");
        operationName.Display();
        var operation = await _client.GetOperationByName(operationName.Value);
        if (operation.IsErrorResult())
        {
            return;
        }
        
        var resp = await _client.DetachOperationToResource(resource.Value.Uid, operation.Value.Id, DateTime.UtcNow);
        if (resp.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine(JsonUtils.Serialize(resp.Value, true));
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}