using DevHabit.Api.Enums;

namespace DevHabit.Api.Dtos.Habit;


public sealed class HabitwithTagsDto
{
    public required string Id { get; init; }

    public required string Name { get; init; }

    public string? Description { get; init; }

    public HabitType Type { get; init; }

    public required FrequencyDto Frequency { get; init; }

    public required TargetDto Target { get; init; }

    public HabitStatus Status { get; init; }

    public required bool IsArchived { get; init; }

    public DateOnly? EndDate { get; init; }

    public MileStoneDto? MileStone { get; init; }

    public required DateTime CreatedAtUtc { get; init; }

    public DateTime? UpdatedAtUtc { get; init; }

    public DateTime? LastCompletedAtUtc { get; init; }
    
    public required string[] tags  { get; init; } 
}
