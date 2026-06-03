using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetOperationStandardsCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public GetOperationStandardsCommand(IProductionIntelligenceClient client)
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
        
        var operationStandards = await _client.GetOperationStandards(new QueryOptions
        {
            Take = takeValue,
            Skip = skipValue,
            Filter = filterValue
        });
        if (operationStandards.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine("Operation Standards:");
        foreach (var operationStandard in operationStandards.Value.Data)
        {
            Console.WriteLine($"- {operationStandard.Id} ({operationStandard.Name})");
        }
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}