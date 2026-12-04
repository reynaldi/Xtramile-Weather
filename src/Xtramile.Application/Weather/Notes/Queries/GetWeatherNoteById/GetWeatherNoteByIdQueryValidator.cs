using FluentValidation;

namespace Xtramile.Application.Weather.Notes.Queries.GetWeatherNoteById;

public sealed class GetWeatherNoteByIdQueryValidator : AbstractValidator<GetWeatherNoteByIdQuery>
{
    public GetWeatherNoteByIdQueryValidator()
    {
        RuleFor(query => query.Id).NotEmpty();
    }
}
