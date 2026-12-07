using Hashing.Cli;

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    // First Ctrl+C: stop cleanly. The process ends with exit code 130.
    e.Cancel = true;
    cancellation.Cancel();
};

var output = new StreamWriter(Console.OpenStandardOutput(), new System.Text.UTF8Encoding(false)) { AutoFlush = true };
var cli = new Cli(output, Console.Error, Console.OpenStandardInput, showProgress: !Console.IsErrorRedirected);
return await cli.RunAsync(args, cancellation.Token);
