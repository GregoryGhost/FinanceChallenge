namespace FinanceChallenge.API.Auth.ArchitectureTests;

using System.Reflection;

using FinanceChallenge.API.Auth.Application.Authentication.RegisterUser;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.API.Auth.Infrastructure.Database;
using FinanceChallenge.API.Auth.Presentation;
using FinanceChallenge.Core.ArchitectureTestsBasement;

[TestFixture]
public sealed class LayerTests : BaseLayerTests
{
    protected override Assembly DomainAssembly { get; init; } = typeof(User).Assembly;

    protected override Assembly PresentationAssembly { get; init; } = typeof(Program).Assembly;

    protected override Assembly InfrastructureAssembly { get; init; } = typeof(AppDbContext).Assembly;

    protected override Assembly ApplicationAssembly { get; init; } = typeof(RegisterUserCommand).Assembly;
}