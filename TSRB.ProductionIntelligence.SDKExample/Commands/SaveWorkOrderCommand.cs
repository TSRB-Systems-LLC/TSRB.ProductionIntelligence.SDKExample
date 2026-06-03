using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class SaveWorkOrderCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public SaveWorkOrderCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var workOrder = new RecordModel();
        
        var workOrderName = BlockControlFactory.GetStringControl("Work Order Name");
        workOrderName.Display();      
        workOrder.Name = workOrderName.Value;
        
        var partName = BlockControlFactory.GetStringControl("Part Name");
        partName.Display();      
        var part = await _client.GetPartByName(partName.Value);
        workOrder["PartRecordId"] = part.Value.Id;
        
        var releaseDate = BlockControlFactory.GetStringControl("Release Date");
        releaseDate.Display();     
        workOrder["ReleaseDate"] = releaseDate.Value;
        
        var expectedCompleteDate = BlockControlFactory.GetStringControl("Expected Complete Date");
        expectedCompleteDate.Display();    
        workOrder["ExpectedCompleteDate"] = expectedCompleteDate.Value;
        
        var workOrderStatus = BlockControlFactory.GetStringControl("Work Order Status");
        workOrderStatus.Display();    
        workOrder["WorkOrderStatus"] = int.Parse(workOrderStatus.Value);
        
        var wo = await _client.SaveWorkOrder(workOrder);
        if (wo.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine(JsonUtils.Serialize(wo, true));
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}