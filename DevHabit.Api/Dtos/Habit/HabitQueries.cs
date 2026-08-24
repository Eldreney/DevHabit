using System.Linq.Expressions;

namespace DevHabit.Api.Dtos.Habit;

internal static class HabitQueries
{
   
    public static Expression<Func<Entities.Habit, HabitDto>> ProjectToDto()
        => habit => new HabitDto()
        {
            Id = habit.Id,
            Name = habit.Name,
            Description = habit.Description,
            Type = habit.Type,
            Frequency = new FrequencyDto()
            {
                FrequencyType = habit.Frequency.FrequencyType,
                TimePerPeriod = habit.Frequency.TimePerPeriod,
            },
            Target = new TargetDto()
            {
                Unit = habit.Target.Unit,
                Value = habit.Target.Value,
            },
            Status = habit.Status,
            IsArchived = habit.IsArchived,
            EndDate = habit.EndDate,
            MileStone = habit.MileStone == null
                ? null
                : new MileStoneDto()
                {
                    Current = habit.MileStone.Current,
                    Target = habit.MileStone.Target,
                },
            CreatedAtUtc = habit.CreatedAtUtc,
            UpdatedAtUtc = habit.UpdatedAtUtc,
            LastCompletedAtUtc = habit.LastCompletedAtUtc,
        };
    
    
    public static Expression<Func<Entities.Habit, HabitwithTagsDto>> ProjectToHabitWitTagDto()
        => habit => new HabitwithTagsDto()
        {
            Id = habit.Id,
            Name = habit.Name,
            Description = habit.Description,
            Type = habit.Type,
            Frequency = new FrequencyDto()
            {
                FrequencyType = habit.Frequency.FrequencyType,
                TimePerPeriod = habit.Frequency.TimePerPeriod,
            },
            Target = new TargetDto()
            {
                Unit = habit.Target.Unit,
                Value = habit.Target.Value,
            },
            Status = habit.Status,
            IsArchived = habit.IsArchived,
            EndDate = habit.EndDate,
            MileStone = habit.MileStone == null
                ? null
                : new MileStoneDto()
                {
                    Current = habit.MileStone.Current,
                    Target = habit.MileStone.Target,
                },
            CreatedAtUtc = habit.CreatedAtUtc,
            UpdatedAtUtc = habit.UpdatedAtUtc,
            LastCompletedAtUtc = habit.LastCompletedAtUtc,
            tags = habit.Tags.Select(t=>t.Name).ToArray()
        };
    
}
