using TSRB.ConsoleUI;
using TSRB.ProductionIntelligence.Sdk;

namespace TSRB.ProductionIntelligence.SDKExample.Commands;

/// <summary>
/// Uses the SDK's <see cref="IProductionIntelligenceRealtimeService"/> to connect to the realtime hub, walk the container
/// tree, and watch a chosen container's live updates until you exit. All the connection, reconnect and
/// resubscribe handling lives in the SDK service, so this command is just navigation UI.
/// </summary>
public class RealtimeNavigationCommand : AsyncCommand
{
    private readonly IProductionIntelligenceRealtimeService _realtime;

    public override bool IsActive { get; } = true;

    public RealtimeNavigationCommand(IProductionIntelligenceRealtimeService realtime)
    {
        _realtime = realtime;
    }

    public override async Task ExecuteAsync()
    {
        // Subscriptions opened while navigating; disposed when we leave the command.
        var navSubscriptions = new List<IDisposable>();

        try
        {
            Console.WriteLine("Connecting to the realtime hub...");
            await _realtime.StartAsync();
            Console.WriteLine("Connected. (auto-reconnects and resubscribes if the connection drops)");

            await NavigateLoop(navSubscriptions);
        }
        catch (Exception e)
        {
            Console.WriteLine();
            Console.WriteLine("Realtime error:");
            Console.WriteLine(e.Message);
        }
        finally
        {
            foreach (var sub in navSubscriptions)
            {
                try
                {
                    sub.Dispose();
                }
                catch
                {
                    // ignore
                }
            }

            try
            {
                await _realtime.StopAsync();
            }
            catch
            {
                // ignore
            }
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private async Task NavigateLoop(List<IDisposable> navSubscriptions)
    {
        var stack = new Stack<string>();
        var currentPath = ""; // tree root

        while (true)
        {
            var children = await GetContainerChildren(currentPath, navSubscriptions);

            Console.WriteLine();
            Console.WriteLine("======================================================");
            Console.WriteLine($"Container: {(string.IsNullOrEmpty(currentPath) ? "/ (root)" : currentPath)}");
            Console.WriteLine("------------------------------------------------------");
            if (children.Count == 0)
            {
                Console.WriteLine("  (no child containers reported)");
            }
            else
            {
                for (var i = 0; i < children.Count; i++)
                {
                    Console.WriteLine($"  {i + 1}. {children[i]}");
                }
            }

            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("  [number]  drill into a child container");
            Console.WriteLine("  w         watch this container for updates");
            Console.WriteLine("  p         jump to a path you type");
            if (stack.Count > 0)
            {
                Console.WriteLine("  b         back");
            }

            Console.WriteLine("  q         quit");
            Console.Write("> ");

            var input = (Console.ReadLine() ?? "").Trim();

            if (string.Equals(input, "q", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (string.Equals(input, "b", StringComparison.OrdinalIgnoreCase))
            {
                if (stack.Count > 0)
                {
                    currentPath = stack.Pop();
                }

                continue;
            }

            if (string.Equals(input, "w", StringComparison.OrdinalIgnoreCase))
            {
                await WatchContainer(currentPath);
                continue;
            }

            if (string.Equals(input, "p", StringComparison.OrdinalIgnoreCase))
            {
                Console.Write("Enter container path: ");
                var typed = (Console.ReadLine() ?? "").Trim();
                if (typed.Length > 0)
                {
                    stack.Push(currentPath);
                    currentPath = typed;
                }

                continue;
            }

            if (int.TryParse(input, out var idx) && idx >= 1 && idx <= children.Count)
            {
                stack.Push(currentPath);
                currentPath = children[idx - 1];
            }
        }
    }

    /// <summary>Subscribe to a container and wait for the first image (child-container list).</summary>
    private async Task<List<string>> GetContainerChildren(string path, List<IDisposable> navSubscriptions)
    {
        var tcs = new TaskCompletionSource<List<string>>(TaskCreationOptions.RunContinuationsAsynchronously);

        var subscription = await _realtime.SubscribeForContainerUpdates(path, update =>
        {
            tcs.TrySetResult(update.ChildContainers.OrderBy(s => s, StringComparer.OrdinalIgnoreCase).ToList());
            return Task.CompletedTask;
        });
        navSubscriptions.Add(subscription);

        var winner = await Task.WhenAny(tcs.Task, Task.Delay(TimeSpan.FromSeconds(5)));
        return winner == tcs.Task ? tcs.Task.Result : new List<string>();
    }

    private async Task WatchContainer(string path)
    {
        Console.Clear();
        Console.WriteLine($"Watching [{(string.IsNullOrEmpty(path) ? "/ (root)" : path)}] for realtime updates.");
        Console.WriteLine("(child-container changes and record property-value updates)");
        Console.WriteLine("Press ENTER to stop watching and return to navigation.");
        Console.WriteLine("======================================================");

        var watchSubscriptions = new List<IDisposable>
        {
            await _realtime.SubscribeForContainerUpdates(path, update =>
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] container [{update.ContainerPath}] children ({update.ChildContainers.Count}):");
                foreach (var child in update.ChildContainers)
                {
                    Console.WriteLine($"    - {child}");
                }

                return Task.CompletedTask;
            }),
            await _realtime.SubscribeForRecordUpdates(path, update =>
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] record [{update.Path}] values:");
                foreach (var prop in update.Properties)
                {
                    Console.WriteLine($"    {prop.PropertyName} = {prop.Value}");
                }

                return Task.CompletedTask;
            })
        };

        // Updates print from the SDK callbacks while this blocks for the keypress.
        await Task.Run(() => Console.ReadLine());

        foreach (var sub in watchSubscriptions)
        {
            sub.Dispose();
        }
    }
}
