namespace FinanceChallenge.Utility.OpenApiSpecFromProto.Tests;

using FinanceChallenge.Tests.Core.Settings;

public class FluentAssertionLicenseInitialization
{
    [SetUp]
    public void Setup()
    {
        AssertionEngineInitializer.AcknowledgeSoftWarning();
    }

    [Test]
    public void Test1()
    {
        Assert.Pass();
    }
}