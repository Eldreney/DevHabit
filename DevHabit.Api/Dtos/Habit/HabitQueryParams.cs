using DevHabit.Api.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DevHabit.Api.Dtos.Habit;

public sealed class HabitQueryParams
{
    [FromQuery(Name = "q")]
    public string? search {get; set; }

    public HabitType? habitType { get; init; }

    public HabitStatus? habitStatus {get; init; }

}
