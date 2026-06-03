using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetWorkOrdersCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public GetWorkOrdersCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var takeValue = 100;
        var skipValue = 0;
        while (true)
        {
            var take = BlockControlFactory.GetStringControl("Take (Default 100)", true);
            take.Display();
            if (string.IsNullOrWhiteSpace(take.Value))
            {
                break;
            }

            if (int.TryParse(take.Value, out var takeInt))
            {
                takeValue = takeInt;
                break;
            }

            Console.WriteLine($"Invalid Take Value [{take.Value}]. Must be an integer");
        }

        while (true)
        {
            var skip = BlockControlFactory.GetStringControl("Skip (Default 0)", true);
            skip.Display();
            if (string.IsNullOrWhiteSpace(skip.Value))
            {
                break;
            }

            if (int.TryParse(skip.Value, out var skipInt))
            {
                skipValue = skipInt;
                break;
            }

            Console.WriteLine($"Invalid Skip Value [{skip.Value}]. Must be an integer");
        }

        FilterGroup? filterValue = null; 
        var filter = BlockControlFactory.GetStringControl("Contains Filter (Default None)", true);
        filter.Display();
        if (string.IsNullOrWhiteSpace(filter.Value) == false)
        {
            filterValue = new FilterGroup
            {
                Operation = "AND",
                Children =
                [
                    new FilterOption
                    {
                        FieldName = "Name",
                        Operator = "like",
                        Value = filter.Value
                    }
                ]
            };
        }
        
        var workOrders = await _client.GetWorkOrders(new QueryOptions
        {
            Take = takeValue,
            Skip = skipValue,
            Filter = filterValue
        });
        if (workOrders.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine("Work Orders:");
        foreach (var operation in workOrders.Value.Data)
        {
            Console.WriteLine($"- {operation.Id} ({operation.Name})");
        }
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}