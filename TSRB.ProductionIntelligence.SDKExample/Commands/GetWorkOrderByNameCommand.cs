using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetWorkOrderByNameCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;
    
    public GetWorkOrderByNameCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var name = BlockControlFactory.GetStringControl("Enter Operation Standard Name");
        name.Display();

        var workOrder = await _client.GetWorkOrderByName(name.Value);
        if (workOrder.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine(JsonUtils.Serialize(workOrder, true));
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}