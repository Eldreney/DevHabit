namespace DevHabit.Api.Dtos.HabitTag;

public sealed record UpsertHabitTagDto
{
    public required ICollection<string> tagIds { get; init; }
}
