using FluentValidation;

namespace Xtramile.Application.Cities.Queries.GetCitiesByCountry;

public sealed class GetCitiesByCountryQueryValidator : AbstractValidator<GetCitiesByCountryQuery>
{
    public GetCitiesByCountryQueryValidator()
    {
        RuleFor(query => query.CountryCode)
            .NotEmpty()
            .Length(2)
            .Matches("^[A-Za-z]{2}$")
            .WithMessage("CountryCode must be a two-letter ISO 3166-1 alpha-2 code.");
    }
}
