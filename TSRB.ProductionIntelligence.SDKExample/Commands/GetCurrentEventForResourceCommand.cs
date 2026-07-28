using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class GetCurrentEventForResourceCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;

    // The well-known event types a resource can raise. The key is the same string carried on
    // IResourceEvent.EventKey and used in the realtime record paths, so it is passed straight
    // through to the SDK. A custom option lets you enter any other key.
    private static readonly (string Label, string EventKey)[] __eventTypes =
    {
        ("Machine State", "MachineState|ResourceStateStart"),
        ("Part Completed", "PartCount|ResourcePartCompleted"),
        ("Operation Attached", "Operation|ResourceAttachOperation"),
        ("Operation Detached", "Operation|ResourceDetachOperation"),
        ("Operator Login", "Operator|ResourceOperatorLogin"),
        ("Operator Logout", "Operator|ResourceOperatorLogout"),
        ("Shift Started", "ShiftChange|ShiftStarted"),
    };

    public override bool IsActive { get; } = true;

    public GetCurrentEventForResourceCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }

    public override async Task ExecuteAsync()
    {
        var resourceIdControl = BlockControlFactory.GetStringControl("Resource Id");
        resourceIdControl.Display();

        var resource = await _client.GetResourceById(ResourceId.Parse(resourceIdControl.Value));
        if (resource.IsErrorResult())
        {
            return;
        }

        var eventKey = PromptForEventKey();

        var currentEvent = await _client.GetCurrentResourceEventOfType(resource.Value.Uid, eventKey);
        if (currentEvent.IsErrorResult())
        {
            return;
        }

        Console.WriteLine();
        if (currentEvent.Value == null)
        {
            Console.WriteLine($"No current '{eventKey}' event for resource [{resource.Value.Id}].");
        }
        else
        {
            var evt = currentEvent.Value;
            Console.WriteLine($"Current '{eventKey}' event for resource [{resource.Value.Id}]:");
            Console.WriteLine($"- Id:        {evt.Id}");
            Console.WriteLine($"- EventTime: {evt.EventTime:u}");
            Console.WriteLine($"- EventKey:  {evt.EventKey}");
            Console.WriteLine();
            Console.WriteLine(JsonUtils.Serialize(evt, pretty: true));
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static string PromptForEventKey()
    {
        Console.WriteLine();
        Console.WriteLine("Select the event type:");
        for (var i = 0; i < __eventTypes.Length; i++)
        {
            Console.WriteLine($"  {i + 1}. {__eventTypes[i].Label}  [{__eventTypes[i].EventKey}]");
        }
        Console.WriteLine($"  {__eventTypes.Length + 1}. Custom (enter an event key)");

        var choiceControl = BlockControlFactory.GetStringControl("Event type number");
        choiceControl.Display();

        if (int.TryParse(choiceControl.Value, out var choice)
            && choice >= 1 && choice <= __eventTypes.Length)
        {
            return __eventTypes[choice - 1].EventKey;
        }

        var customKeyControl = BlockControlFactory.GetStringControl("Event key");
        customKeyControl.Display();
        return customKeyControl.Value;
    }
}
