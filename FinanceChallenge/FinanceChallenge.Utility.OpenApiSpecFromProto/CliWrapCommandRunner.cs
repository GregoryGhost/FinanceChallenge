namespace FinanceChallenge.Utility.OpenApiSpecFromProto;

using CliWrap;
using CliWrap.Buffered;

internal sealed class CliWrapCommandRunner : ICommandRunner
{
    public async Task RunAsync(string fileName, string arguments, CancellationToken cancellationToken)
    {
        var result = await Cli.Wrap(fileName)
            .WithArguments(arguments)
            .WithValidation(CommandResultValidation.None)
            .ExecuteBufferedAsync(cancellationToken)
            .ConfigureAwait(false);

        if (!string.IsNullOrWhiteSpace(result.StandardOutput))
        {
            Console.WriteLine(result.StandardOutput.Trim());
        }

        if (!string.IsNullOrWhiteSpace(result.StandardError))
        {
            Console.WriteLine(result.StandardError.Trim());
        }

        if (result.ExitCode != 0)
        {
            throw new InvalidOperationException($"Command '{fileName} {arguments}' failed: {result.StandardError}");
        }
    }
}


