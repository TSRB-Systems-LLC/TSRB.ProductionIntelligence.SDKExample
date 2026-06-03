using DustInTheWind.ConsoleTools.Controls.InputControls;
using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Data.Common.Models.Metadata;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class AddOperatorsCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public AddOperatorsCommand(IProductionIntelligenceClient client)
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

        var operators = new List<MetadataModel>();
        while (true)
        {
            var addOperator = BlockControlFactory.GetYesNoControl("Add an operator");
            addOperator.Display();
            if (addOperator.Answer != YesNoAnswer.Yes)
            {
                break;
            }

            var operatorModel = new MetadataModel();
            var opName = BlockControlFactory.GetStringControl("Operator Name");
            opName.Display();
            operatorModel.Name = opName.Value.Trim();
            var opId = BlockControlFactory.GetStringControl("Operator Id");
            opId.Display();
            operatorModel.Name = opName.Value.Trim();
            operatorModel["Identifier"] = opId.Value.Trim();
            
            operators.Add(operatorModel);
        }
        
        var resp = await _client.AddOperators(operators);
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