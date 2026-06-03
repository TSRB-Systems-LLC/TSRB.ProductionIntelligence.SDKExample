using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class LogoutOperatorToResourceCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public LogoutOperatorToResourceCommand(IProductionIntelligenceClient client)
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
        
        var operatorName = BlockControlFactory.GetStringControl("Operator Name");
        operatorName.Display();
        
        var operator1 = await _client.GetOperatorByName(operatorName.Value);
        if (operator1.IsErrorResult())
        {
            return;
        }
        
        var resp = await _client.LogoutOperatorToResource(resource.Value.Uid, operator1.Value.Id, DateTime.UtcNow);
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