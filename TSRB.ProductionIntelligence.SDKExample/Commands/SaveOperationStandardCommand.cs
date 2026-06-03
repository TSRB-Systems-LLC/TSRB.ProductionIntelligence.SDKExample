using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class SaveOperationStandardCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public SaveOperationStandardCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var operationStandard = new RecordModel();
        
        var operationStandardName = BlockControlFactory.GetStringControl("Operation Standard Name");
        operationStandardName.Display();
        operationStandard.Name = operationStandardName.Value;
        
        var partName = BlockControlFactory.GetStringControl("Part Name");
        partName.Display();       
        var part = await _client.GetPartByName(partName.Value);
        operationStandard["PartRecordId"] = part.Value.Id;
        
        var seqNoVal = BlockControlFactory.GetStringControl("SeqNo");
        seqNoVal.Display();      
        operationStandard["SeqNo"] = seqNoVal.Value;
        
        var cycleTimeMs = BlockControlFactory.GetStringControl("Cycle Time (Milliseconds)");
        cycleTimeMs.Display();      
        operationStandard["CycleTime"] = long.Parse(cycleTimeMs.Value);
        
        var setupTimeMs = BlockControlFactory.GetStringControl("Setup Time (Milliseconds)");
        setupTimeMs.Display();     
        operationStandard["SetupTime"] = long.Parse(setupTimeMs.Value);
        
        var materialConveyanceTimeMs = BlockControlFactory.GetStringControl("Material Conveyance (Milliseconds)");
        materialConveyanceTimeMs.Display();     
        operationStandard["MaterialConveyanceTime"] = long.Parse(materialConveyanceTimeMs.Value);
        
        var descriptionVal = BlockControlFactory.GetStringControl("Description");
        descriptionVal.Display();     
        operationStandard["Description"] = descriptionVal.Value;
        
        var opStd = await _client.SaveOperationStandard(operationStandard);
        if (opStd.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine(JsonUtils.Serialize(opStd, true));
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}