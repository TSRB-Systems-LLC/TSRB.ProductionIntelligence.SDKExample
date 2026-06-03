using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetOperationStandardByNameCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;
    
    public GetOperationStandardByNameCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var name = BlockControlFactory.GetStringControl("Enter Operation Standard Name");
        name.Display();

        var operationStandard = await _client.GetOperationStandardByName(name.Value);
        if (operationStandard.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine(JsonUtils.Serialize(operationStandard, true));
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}