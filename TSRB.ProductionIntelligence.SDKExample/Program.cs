// See https://aka.ms/new-console-template for more information

using System.Text.Json.Serialization;
using DustInTheWind.ConsoleTools.Controls.Menus;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using TSRB.Common;
using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Sdk;
using TSRB.ProductionIntelligence.SDKExample.Commands;

namespace TSRB.ProductionIntelligence.SDKExample
{

    public static class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Production Intelligence SDK Example");
            Console.WriteLine();
            Console.WriteLine("Enter the required information to connect to the Production Intelligence API");
            Console.WriteLine();
            var mainUrl = BlockControlFactory.GetStringControl("Production Intelligence Main Url");
            mainUrl.Display();
            var tenantName = BlockControlFactory.GetStringControl("Tenant Name");
            tenantName.Display();
            var bearerToken = BlockControlFactory.GetStringControl("Bearer Token");
            bearerToken.Display();

            var sc = new ServiceCollection();

            sc.AddProductionIntelligenceClient(o =>
            {
                o.MainUrl = mainUrl.Value; //"https://demo.pi.tsrbsys.com/";
                o.BearerToken = bearerToken.Value;
                o.TenantName = tenantName.Value;
            });

            var serviceProvider = sc.BuildServiceProvider();

            var client = serviceProvider.GetRequiredService<IProductionIntelligenceClient>();
            var realtimeService = serviceProvider.GetRequiredService<IProductionIntelligenceRealtimeService>();

            var sdkMenu = new TextMenuControl("Production Intelligence SDK Examples", "Select a api request to run",
                ConsoleColor.Cyan);
            var exit = false;
            sdkMenu.AddCommandItem("1", "Get All States", new GetAllStatesCommand(client));
            sdkMenu.AddCommandItem("2", "Get States For Resource", new GetStatesForResourceCommand(client));
            sdkMenu.AddCommandItem("3", "Get All Reject Reasons", new GetAllRejectReasonsCommand(client));
            sdkMenu.AddCommandItem("4", "Get Rejects For Resource", new GetRejectsForResourceCommand(client));
            sdkMenu.AddCommandItem("5", "Get Operation By Id", new GetOperationByIdCommand(client));
            sdkMenu.AddCommandItem("6", "Get Operation By Id", new GetOperationByNameCommand(client));
            sdkMenu.AddCommandItem("7", "Get Operations", new GetOperationsCommand(client));
            sdkMenu.AddCommandItem("8", "Get Operation Standard By Id", new GetOperationStandardByIdCommand(client));
            sdkMenu.AddCommandItem("9", "Get Operation Standard By Name",
                new GetOperationStandardByNameCommand(client));
            sdkMenu.AddCommandItem("10", "Get Operation Standards", new GetOperationStandardsCommand(client));
            sdkMenu.AddCommandItem("11", "Get Part By Id", new GetPartByIdCommand(client));
            sdkMenu.AddCommandItem("12", "Get Part By Name", new GetPartByNameCommand(client));
            sdkMenu.AddCommandItem("13", "Get Parts", new GetPartsByCommand(client));
            sdkMenu.AddCommandItem("14", "Get Work Order By Id", new GetWorkOrderByIdCommand(client));
            sdkMenu.AddCommandItem("15", "Get Work Order By Name", new GetWorkOrderByNameCommand(client));
            sdkMenu.AddCommandItem("16", "Get Work Orders", new GetWorkOrdersCommand(client));
            sdkMenu.AddCommandItem("17", "Get Resources", new GetOperatorsCommand(client));
            sdkMenu.AddCommandItem("18", "Get Operators", new GetOperatorsCommand(client));
            sdkMenu.AddCommandItem("19", "Add Good Parts To Resource", new AddGoodPartsToResourceCommand(client));
            sdkMenu.AddCommandItem("20", "Add Operators", new AddOperatorsCommand(client));
            sdkMenu.AddCommandItem("21", "Change State Of Resource", new ChangeStateOfResourceCommand(client));
            sdkMenu.AddCommandItem("22", "Attach Operation To Resource", new AttachOperationToResourceCommand(client));
            sdkMenu.AddCommandItem("23", "Detach Operation To Resource", new DetachOperationToResourceCommand(client));
            sdkMenu.AddCommandItem("24", "Login Operator To Resource", new LoginOperatorToResourceCommand(client));
            sdkMenu.AddCommandItem("25", "Logout Operator To Resource", new LogoutOperatorToResourceCommand(client));
            sdkMenu.AddCommandItem("26", "Save Work Order", new SaveWorkOrderCommand(client));
            sdkMenu.AddCommandItem("27", "Save Operation Standard", new SaveOperationStandardCommand(client));
            sdkMenu.AddCommandItem("28", "Save Operation", new SaveOperationCommand(client));
            sdkMenu.AddCommandItem("29", "Save Part", new SavePartCommand(client));
            sdkMenu.AddCommandItem("30", "Create Webhook", new CreateWebhookCommand(client));
            sdkMenu.AddCommandItem("31", "Connect To Realtime And Navigate Containers",
                new RealtimeNavigationCommand(realtimeService));
            sdkMenu.AddCommandItem("32", "Get Current Event Of Type For Resource",
                new GetCurrentEventForResourceCommand(client));
            sdkMenu.AddCommandItem("q", "Exit", new ActionCommand(() => exit = true));

            while (!exit)
            {
                Console.Clear();
                sdkMenu.Display();
            }
        }
    }
}

namespace TSRB.ProductionIntelligence.SDKExample.Commands
{
    public static class ConsoleExtensions
    {
        public static bool IsErrorResult<T>(this Result<T> result)
        {
            if (result.IsFaulted)
            {
                Console.WriteLine("Error Returned");
                Console.WriteLine(result.Exception!.Message);
                Console.WriteLine();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();

                return true;
            }

            return false;
        }
    }
}