using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class SaveOperationCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public SaveOperationCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var operation = new RecordModel();
        
        var operationName = BlockControlFactory.GetStringControl("Operation Name");
        operationName.Display();
        operation.Name = operationName.Value;
        
        var partName = BlockControlFactory.GetStringControl("Part Name");
        partName.Display();
        var part = await _client.GetPartByName(partName.Value);
        operation["PartRecordId"] = part.Value.Id;
        
        var operationStandardName = BlockControlFactory.GetStringControl("Operation Standard Name");
        operationStandardName.Display();
        var operationStandard = await _client.GetOperationStandardByName(operationStandardName.Value);
        operation["OperationStandardRecordId"] = operationStandard.Value.Id;
        
        var workOrderName = BlockControlFactory.GetStringControl("Work Order Name");
        workOrderName.Display();
        var workOrder = await _client.GetWorkOrderByName(workOrderName.Value);
        operation["WorkOrderRecordId"] = workOrder.Value.Id;
        
        var resourceName = BlockControlFactory.GetStringControl("ResourceName");
        resourceName.Display();
        var resource = await _client.GetResourceByName(resourceName.Value);
        operation["ResourceUid"] = resource.Value.Uid;
        
        var quantityVal = BlockControlFactory.GetStringControl("Quantity");
        quantityVal.Display();
        operation["Quantity"] = long.Parse(quantityVal.Value);
        
        var statusVal = BlockControlFactory.GetStringControl("Status");
        statusVal.Display();       
        operation["Status"] = long.Parse(statusVal.Value);
        
        var startDateVal = BlockControlFactory.GetStringControl("Start Date");
        startDateVal.Display();      
        operation["StartDate"] = startDateVal.Value;
        
        var endDateVal = BlockControlFactory.GetStringControl("End Date");
        endDateVal.Display();     
        operation["EndDate"] = endDateVal.Value;
        
        var op = await _client.SaveOperation(operation);
        if (op.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine(JsonUtils.Serialize(op, true));
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}