using NSubstitute;
using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Application.Countries.Queries.GetCountries;
using Xtramile.Domain.Countries;

namespace Xtramile.Tests.Application;

[TestClass]
public sealed class GetCountriesQueryHandlerTests
{
    [TestMethod]
    public async Task Handle_ReturnsCountriesMappedToDtos()
    {
        var countries = new List<Country>
        {
            new("ID", "Indonesia"),
            new("JP", "Japan")
        };

        var repository = Substitute.For<ICountryRepository>();
        repository.ListAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<Country>>(countries));

        var handler = new GetCountriesQueryHandler(repository);

        var result = await handler.Handle(new GetCountriesQuery(), CancellationToken.None);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("ID", result[0].Code);
        Assert.AreEqual("Indonesia", result[0].Name);
        Assert.AreEqual("JP", result[1].Code);
    }
}
