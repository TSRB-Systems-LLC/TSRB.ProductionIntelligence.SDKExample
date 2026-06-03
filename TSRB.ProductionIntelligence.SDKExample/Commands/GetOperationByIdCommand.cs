using System.Windows.Input;
using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetOperationByIdCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public GetOperationByIdCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }

    public override async Task ExecuteAsync()
    {
        var id = BlockControlFactory.GetStringControl("Enter Operation Record Id (Guid Format)");
        id.Display();

        var operation = await _client.GetOperationById(RecordId.Parse(id.Value));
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