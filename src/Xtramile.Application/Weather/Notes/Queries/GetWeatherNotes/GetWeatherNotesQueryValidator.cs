using FluentValidation;

namespace Xtramile.Application.Weather.Notes.Queries.GetWeatherNotes;

public sealed class GetWeatherNotesQueryValidator : AbstractValidator<GetWeatherNotesQuery>
{
    public GetWeatherNotesQueryValidator()
    {
        RuleFor(query => query.CityName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(query => query.CountryCode)
            .Length(2)
            .Matches("^[A-Za-z]{2}$")
            .WithMessage("CountryCode must be a two-letter ISO 3166-1 alpha-2 code.")
            .When(query => !string.IsNullOrWhiteSpace(query.CountryCode));
    }
}
