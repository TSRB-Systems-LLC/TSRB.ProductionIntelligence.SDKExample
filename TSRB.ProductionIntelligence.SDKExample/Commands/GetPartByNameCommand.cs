using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetPartByNameCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;
    
    public GetPartByNameCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var name = BlockControlFactory.GetStringControl("Enter Part Name");
        name.Display();
        
        var part = await _client.GetPartByName(name.Value);
        if (part.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine(JsonUtils.Serialize(part, true));
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}