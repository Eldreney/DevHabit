using System.Collections.ObjectModel;
using DevHabit.Api.Enums;

namespace DevHabit.Api.Entities;

public class Habit
{
    public required string Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public HabitType Type { get; set; }

    public Frequency Frequency { get; set; } = null!;

    public Target Target { get; set; } = null!;
    
    public HabitStatus Status { get; set; }
    
    public bool IsArchived { get; set; }
    
    public DateOnly? EndDate { get; set; }
    
    public MileStone? MileStone { get; set; }
    
    public DateTime CreatedAtUtc { get; set; }
    
    public DateTime? UpdatedAtUtc { get; set; }
    
    public DateTime? LastCompletedAtUtc { get; set; }

    public ICollection<HabitTag> HabitTags { get; } = new List<HabitTag>();
    
    public ICollection<Tag> Tags { get; } = new List<Tag>();
}



public sealed class Frequency
{
    public FrequencyType FrequencyType { get; set; }
    public int TimePerPeriod { get; set; }
}



public sealed class Target
{
    public int Value { get; set; }
    public string Unit { get; set; } = string.Empty;
}


public sealed class MileStone
{
    public int Target { get; set; }
    public int Current {get; set; }
}
