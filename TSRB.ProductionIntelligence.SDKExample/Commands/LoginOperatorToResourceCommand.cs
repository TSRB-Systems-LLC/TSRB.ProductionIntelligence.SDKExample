using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class LoginOperatorToResourceCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public LoginOperatorToResourceCommand(IProductionIntelligenceClient client)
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
        
        Console.Write("Resource: ");
        Console.WriteLine(JsonUtils.Serialize(resource.Value, true));
        
        var operatorName = BlockControlFactory.GetStringControl("Operator Name");
        operatorName.Display();
        
        var operator1 = await _client.GetOperatorByName(operatorName.Value);
        if (operator1.IsErrorResult())
        {
            return;
        }
        
        Console.Write("Operator: ");
        Console.WriteLine(JsonUtils.Serialize(operator1.Value, true));
        
        var resp = await _client.LoginOperatorToResource(resource.Value!.Uid, operator1.Value!.Id, DateTime.UtcNow);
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