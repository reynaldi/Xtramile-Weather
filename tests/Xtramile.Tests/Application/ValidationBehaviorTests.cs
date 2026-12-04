using FluentValidation;
using FluentValidation.Results;
using MediatR;
using NSubstitute;
using Xtramile.Application.Common.Behaviors;
using Xtramile.Application.Countries.Queries.GetCountries;

namespace Xtramile.Tests.Application;

[TestClass]
public sealed class ValidationBehaviorTests
{
    [TestMethod]
    public async Task Handle_InvalidRequest_ThrowsAndDoesNotCallNext()
    {
        var validator = Substitute.For<IValidator<GetCountriesQuery>>();
        validator.ValidateAsync(
                Arg.Any<ValidationContext<GetCountriesQuery>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new ValidationResult(
                [new ValidationFailure("CountryCode", "CountryCode is required.")])));

        var behavior = new ValidationBehavior<GetCountriesQuery, IReadOnlyList<CountryDto>>(
            [validator]);

        var nextCalled = false;
        RequestHandlerDelegate<IReadOnlyList<CountryDto>> next = _ =>
        {
            nextCalled = true;
            return Task.FromResult<IReadOnlyList<CountryDto>>(Array.Empty<CountryDto>());
        };

        await Assert.ThrowsExactlyAsync<ValidationException>(
            () => behavior.Handle(new GetCountriesQuery(), next, CancellationToken.None));

        Assert.IsFalse(nextCalled);
    }

    [TestMethod]
    public async Task Handle_ValidRequest_CallsNext()
    {
        var validator = Substitute.For<IValidator<GetCountriesQuery>>();
        validator.ValidateAsync(
                Arg.Any<ValidationContext<GetCountriesQuery>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new ValidationResult()));

        var behavior = new ValidationBehavior<GetCountriesQuery, IReadOnlyList<CountryDto>>(
            [validator]);

        var nextCalled = false;
        RequestHandlerDelegate<IReadOnlyList<CountryDto>> next = _ =>
        {
            nextCalled = true;
            return Task.FromResult<IReadOnlyList<CountryDto>>(Array.Empty<CountryDto>());
        };

        var result = await behavior.Handle(
            new GetCountriesQuery(),
            next,
            CancellationToken.None);

        Assert.IsTrue(nextCalled);
        Assert.AreEqual(0, result.Count);
    }
}
