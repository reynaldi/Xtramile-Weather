using Xtramile.API.Controllers;
using Xtramile.Domain.Countries;

namespace Xtramile.Tests.Architecture;

[TestClass]
public sealed class LayerBoundaryTests
{
    [TestMethod]
    public void Domain_ShouldNotReferenceFrameworksOrOtherLayers()
    {
        var references = typeof(Country).Assembly
            .GetReferencedAssemblies()
            .Select(assembly => assembly.Name)
            .Where(name => name is not null)
            .ToArray();

        Assert.IsFalse(references.Any(name => name!.StartsWith("Microsoft.", StringComparison.Ordinal)));
        Assert.IsFalse(references.Any(name => name!.StartsWith("Xtramile.", StringComparison.Ordinal)));
        Assert.IsFalse(references.Contains("MediatR"));
        Assert.IsFalse(references.Contains("FluentValidation"));
    }

    [TestMethod]
    public void Application_ShouldNotReferenceInfrastructureEfCoreOrAspNetCore()
    {
        var references = typeof(Xtramile.Application.DependencyInjection).Assembly
            .GetReferencedAssemblies()
            .Select(assembly => assembly.Name)
            .Where(name => name is not null)
            .ToArray();

        Assert.IsFalse(references.Contains("Xtramile.Infrastructure"));
        Assert.IsFalse(references.Any(name => name!.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal)));
        Assert.IsFalse(references.Any(name => name!.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void Api_ShouldNotReferenceEfCoreDirectly()
    {
        var references = typeof(WeatherController).Assembly
            .GetReferencedAssemblies()
            .Select(assembly => assembly.Name)
            .Where(name => name is not null)
            .ToArray();

        Assert.IsFalse(references.Any(name => name!.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal)));
    }
}
