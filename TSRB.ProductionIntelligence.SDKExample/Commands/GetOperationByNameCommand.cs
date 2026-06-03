using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetOperationByNameCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;
    
    public GetOperationByNameCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var name = BlockControlFactory.GetStringControl("Enter Operation Name");
        name.Display();

        var operation = await _client.GetOperationByName(name.Value);
        if (operation.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine(JsonUtils.Serialize(operation, true));
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}