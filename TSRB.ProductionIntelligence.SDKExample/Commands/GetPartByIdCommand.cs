using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetPartByIdCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public GetPartByIdCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var id = BlockControlFactory.GetStringControl("Enter Part Record Id (Guid Format)");
        id.Display();   

        var part = await _client.GetPartById(RecordId.Parse(id.Value));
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