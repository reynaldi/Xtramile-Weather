using NSubstitute;
using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Application.Cities.Queries.GetCitiesByCountry;
using Xtramile.Application.Common.Exceptions;
using Xtramile.Domain.Cities;
using Xtramile.Domain.Countries;

namespace Xtramile.Tests.Application;

[TestClass]
public sealed class GetCitiesByCountryQueryHandlerTests
{
    [TestMethod]
    public async Task Handle_ExistingCountry_ReturnsCities()
    {
        var countries = Substitute.For<ICountryRepository>();
        countries.FindByCodeAsync("ID", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<Country?>(new Country("ID", "Indonesia")));

        var cities = Substitute.For<ICityRepository>();
        cities.ListByCountryAsync("ID", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<City>>(new List<City>
            {
                new(1, "Jakarta", "ID"),
                new(2, "Bandung", "ID")
            }));

        var handler = new GetCitiesByCountryQueryHandler(countries, cities);

        var result = await handler.Handle(new GetCitiesByCountryQuery("id"), CancellationToken.None);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("Jakarta", result[0].Name);
        await countries.Received(1).FindByCodeAsync("ID", Arg.Any<CancellationToken>());
    }

    [TestMethod]
    public async Task Handle_UnknownCountry_ThrowsNotFound()
    {
        var countries = Substitute.For<ICountryRepository>();
        countries.FindByCodeAsync("ZZ", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<Country?>(null));

        var cities = Substitute.For<ICityRepository>();
        var handler = new GetCitiesByCountryQueryHandler(countries, cities);

        await Assert.ThrowsExactlyAsync<NotFoundException>(
            () => handler.Handle(new GetCitiesByCountryQuery("ZZ"), CancellationToken.None));

        await cities.DidNotReceive().ListByCountryAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }
}
