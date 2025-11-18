namespace FinanceChallenge.Utility.OpenApiSpecFromProto.IntegrationTests;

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