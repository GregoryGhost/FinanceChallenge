namespace FinanceChallenge.Utility.OpenApiSpecFromProto.Tests.TestDoubles;

using System;
using System.Collections.Generic;
using FinanceChallenge.Utility.OpenApiSpecFromProto;

internal sealed class TestEnvironmentVariableProvider : IEnvironmentVariableProvider
{
    private readonly Dictionary<string, string?> _variables = new(StringComparer.OrdinalIgnoreCase);

    public void Set(string name, string? value)
    {
        _variables[name] = value;
    }

    public string? GetEnvironmentVariable(string name)
    {
        return _variables.TryGetValue(name, out var value) ? value : null;
    }
}


