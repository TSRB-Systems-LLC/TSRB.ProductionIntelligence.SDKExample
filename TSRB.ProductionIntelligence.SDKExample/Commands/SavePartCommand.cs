using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class SavePartCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public SavePartCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var part = new RecordModel();
        
        var partName = BlockControlFactory.GetStringControl("Part Name");
        partName.Display();       
        part.Name = partName.Value;
        
        var descriptionVal = BlockControlFactory.GetStringControl("Description");
        descriptionVal.Display();      
        part["Description"] = descriptionVal.Value;
        
        var unitOfMeasureVal = BlockControlFactory.GetStringControl("Unit Of Measure");
        unitOfMeasureVal.Display();     
        part["UnitOfMeasure"] = unitOfMeasureVal.Value;
        
        var categoryMs = BlockControlFactory.GetStringControl("Category");
        categoryMs.Display();     
        part["Category"] = categoryMs.Value;
        
        var p = await _client.SavePart(part);
        if (p.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine(JsonUtils.Serialize(p, true));
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}