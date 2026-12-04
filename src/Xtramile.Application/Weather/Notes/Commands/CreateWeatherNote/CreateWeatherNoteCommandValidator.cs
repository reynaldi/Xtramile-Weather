using FluentValidation;
using Xtramile.Domain.Notes;

namespace Xtramile.Application.Weather.Notes.Commands.CreateWeatherNote;

public sealed class CreateWeatherNoteCommandValidator : AbstractValidator<CreateWeatherNoteCommand>
{
    public CreateWeatherNoteCommandValidator()
    {
        RuleFor(command => command.CountryCode)
            .NotEmpty()
            .Length(2)
            .Matches("^[A-Za-z]{2}$")
            .WithMessage("CountryCode must be a two-letter ISO 3166-1 alpha-2 code.");

        RuleFor(command => command.CityName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(command => command.Content)
            .NotEmpty()
            .MaximumLength(WeatherNote.MaxContentLength);
    }
}
