using DustInTheWind.ConsoleTools.Controls.Menus;
using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Data.Common.Models.Webhooks;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

public class CreateWebhookCommand : AsyncCommand
{
    private readonly IProductionIntelligenceClient _client;
    
    public override bool IsActive { get; } = true;

    public CreateWebhookCommand(IProductionIntelligenceClient client)
    {
        _client = client;
    }
    
    public override async Task ExecuteAsync()
    {
        var webhookName = BlockControlFactory.GetStringControl("Webhook Name");
        webhookName.Display();
        
        var destinationUrl = BlockControlFactory.GetStringControl("Resource Id");
        destinationUrl.Display();

        var subs = new List<WebhookSubscriptionInfo>();

        bool cont = true;
        while (cont)
        {
            cont = false;
            
            string? eventType = null;
            int idx = 1;
            var eventTypes = new TextMenuControl("Event Types", "Select event type",
                ConsoleColor.Cyan);

            if (subs.Any(el => el.EventKey == "Operation|ResourceAttachOperation") == false)
            {
                eventTypes.AddCommandItem(idx.ToString(), "ResourceAttachOperationEvent", new ActionCommand(() =>
                {
                    subs.Add(new WebhookSubscriptionInfo()
                    {
                        EventKey = "Operation|ResourceAttachOperation",
                        QueryOptions = new QueryOptions()
                    });
                }));
                
                idx++;
                cont = true;
            }

            if (subs.Any(el => el.EventKey == "Operation|ResourceDetachOperation") == false)
            {
                eventTypes.AddCommandItem(idx.ToString(), "ResourceDetachOperationEvent", new ActionCommand(() =>
                {
                    subs.Add(new WebhookSubscriptionInfo()
                    {
                        EventKey = "Operation|ResourceDetachOperation",
                        QueryOptions = new QueryOptions()
                    });
                }));
                
                idx++;
                cont = true;
            }

            if (subs.Any(el => el.EventKey == "Operator|ResourceOperatorLogin") == false)
            {
                eventTypes.AddCommandItem(idx.ToString(), "ResourceOperatorLoginEvent", new ActionCommand(() =>
                {
                    subs.Add(new WebhookSubscriptionInfo()
                    {
                        EventKey = "Operator|ResourceOperatorLogin",
                        QueryOptions = new QueryOptions()
                    });
                }));
                
                idx++;
                cont = true;
            }

            if (subs.Any(el => el.EventKey == "Operator|ResourceOperatorLogout") == false)
            {
                eventTypes.AddCommandItem(idx.ToString(), "ResourceOperatorLogoutEvent", new ActionCommand(() =>
                {
                    subs.Add(new WebhookSubscriptionInfo()
                    {
                        EventKey = "Operator|ResourceOperatorLogout",
                        QueryOptions = new QueryOptions()
                    });
                }));
                
                idx++;
                cont = true;
            }

            if (subs.Any(el => el.EventKey == "PartCount|ResourcePartCompleted") == false)
            {
                eventTypes.AddCommandItem(idx.ToString(), "ResourcePartCompletedEvent", new ActionCommand(() =>
                {
                    subs.Add(new WebhookSubscriptionInfo()
                    {
                        EventKey = "PartCount|ResourcePartCompleted",
                        QueryOptions = new QueryOptions()
                    });
                }));
                
                idx++;
                cont = true;
            }

            if (subs.Any(el => el.EventKey == "MachineState|ResourceStateStart") == false)
            {
                eventTypes.AddCommandItem(idx.ToString(), "ResourceStateStartEvent", new ActionCommand(() =>
                {
                    subs.Add(new WebhookSubscriptionInfo()
                    {
                        EventKey = "MachineState|ResourceStateStart",
                        QueryOptions = new QueryOptions()
                    });
                }));
                
                cont = true;
            }

            eventTypes.AddCommandItem("n", "No More", new ActionCommand(() =>
            {
                cont = false;
            }));
                
            if (cont)
            {
                eventTypes.Display();
            }
        }

        var subResp = await _client.CreateWebhookSubscription(new WebhookDefinitionModel
        {
            AllowCertificateError = true,
            DestinationUrl = destinationUrl.Value,
            Name = webhookName.Value,
            EventSubscriptions = new Json<List<WebhookSubscriptionInfo>>(subs)
        });
        if (subResp.IsErrorResult())
        {
            return;
        }
        
        Console.WriteLine(JsonUtils.Serialize(subResp.Value, true));
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}