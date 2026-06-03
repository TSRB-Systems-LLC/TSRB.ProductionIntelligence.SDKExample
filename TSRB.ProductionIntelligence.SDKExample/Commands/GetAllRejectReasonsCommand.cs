using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetAllRejectReasonsCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;

    public override bool IsActive { get; } = true;

    public GetAllRejectReasonsCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var rejectReasons = await _client.GetAllRejectReasons();
        Console.WriteLine("All Reject Reasons:");
        if (rejectReasons.IsErrorResult())
        {
            return;
        }
        
        foreach (var reason in rejectReasons.Value)
        {
            Console.WriteLine($"- {reason.Id}: {reason.Name}");
        }
        
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}