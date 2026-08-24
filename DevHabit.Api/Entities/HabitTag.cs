namespace DevHabit.Api.Entities;

public sealed class HabitTag
{
    public required string HabitId { get; set; }
    public required string TagId { get; set; }
    public DateTime CreatedAt { get; set; }
}
