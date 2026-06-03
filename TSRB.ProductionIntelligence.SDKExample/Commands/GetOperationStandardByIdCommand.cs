using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetOperationStandardByIdCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public GetOperationStandardByIdCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var id = BlockControlFactory.GetStringControl("Enter Operation Standard Record Id (Guid Format)");
        id.Display();
        
        var operationStandard = await _client.GetOperationById(RecordId.Parse(id.Value));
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