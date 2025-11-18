namespace FinanceChallenge.Utility.OpenApiSpecFromProto;

using System.Threading;
using System.Threading.Tasks;

public interface ICommandRunner
{
    Task RunAsync(string fileName, string arguments, CancellationToken cancellationToken);
}


