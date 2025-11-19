namespace FinanceChallenge.Utility.OpenApiSpecFromProto;

internal sealed class EnvironmentVariableProvider : IEnvironmentVariableProvider
{
    public string? GetEnvironmentVariable(string name)
    {
        return Environment.GetEnvironmentVariable(name);
    }
}


