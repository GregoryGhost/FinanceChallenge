namespace FinanceChallenge.Tests.Core.Settings;

/// <summary>
/// A helper attribute to turn off the license warning of FluentAssertion NuGet package.
/// </summary>
/// <remark>
/// It should be used as attribute only for test classes.
/// </remark>
[AttributeUsage(AttributeTargets.Class)]
public class FluentAssertionLicenseWarningTurnOff : Attribute
{
    /// <summary>
    /// Set off the warning message.
    /// </summary>
    public FluentAssertionLicenseWarningTurnOff()
    {
        AssertionEngineInitializer.AcknowledgeSoftWarning();
    }
}
