using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class AddGoodPartsToResourceCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;

    public override bool IsActive { get; } = true;

    public AddGoodPartsToResourceCommand(IProductionIntelligenceClient client)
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

        var countValue = 1;
        while (true)
        {
            var count = BlockControlFactory.GetStringControl("Count (Default 1)", true);
            count.Display();
            if (string.IsNullOrWhiteSpace(count.Value))
            {
                break;
            }

            if (int.TryParse(count.Value, out var countInt))
            {
                countValue = countInt;
                break;
            }

            Console.WriteLine($"Invalid Count Value [{count.Value}]. Must be an integer");
        }
        
        var resp = await _client.AddGoodPartsToResource(resource.Value.Uid, countValue, DateTime.UtcNow);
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