namespace FinanceChallenge.Utility.OpenApiSpecFromProto;

public interface IEnvironmentVariableProvider
{
    string? GetEnvironmentVariable(string name);
}


