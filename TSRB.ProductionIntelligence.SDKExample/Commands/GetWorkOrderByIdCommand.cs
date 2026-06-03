using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetWorkOrderByIdCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public GetWorkOrderByIdCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var id = BlockControlFactory.GetStringControl("Enter Work Order Record Id (Guid Format)");
        id.Display();
        
        var workOrder = await _client.GetWorkOrderById(RecordId.Parse(id.Value));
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