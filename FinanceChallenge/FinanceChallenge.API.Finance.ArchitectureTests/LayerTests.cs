namespace FinanceChallenge.API.Finance.ArchitectureTests;

using System.Reflection;

using FinanceChallenge.API.Finance.Application.Currencies.GetCurrencies;
using FinanceChallenge.API.Finance.Domain.Currencies;
using FinanceChallenge.API.Finance.Infrastructure.Database;
using FinanceChallenge.API.Finance.Presentation;
using FinanceChallenge.Core.ArchitectureTestsBasement;

[TestFixture]
public class LayerTests: BaseLayerTests
{
    protected override Assembly DomainAssembly { get; init; } = typeof(Currency).Assembly;

    protected override Assembly PresentationAssembly { get; init; } = typeof(Program).Assembly;

    protected override Assembly InfrastructureAssembly { get; init; } = typeof(AppDbContext).Assembly;

    protected override Assembly ApplicationAssembly { get; init; } = typeof(GetCurrenciesQuery).Assembly;
}