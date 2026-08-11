using DevHabit.Api.Entities;
using DevHabit.Api.Enums;

namespace DevHabit.Api.Dtos.Habit;

internal static class HabitMappings
{

    public static HabitDto ToDto(this Entities.Habit habit)
    =>  new HabitDto()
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


    public static Entities.Habit ToEntity(this CreateHabitDto dto)
    {
        Entities.Habit habit = new()
        {
            Id = $"h_{Guid.CreateVersion7()}",
            Name=dto.Name,
            Description=dto.Description,
            Type=dto.Type,
            Frequency=new Frequency()
            {
                FrequencyType =  dto.Frequency.FrequencyType,
                TimePerPeriod =  dto.Frequency.TimePerPeriod,
            },
            Target = new  Target()
            {
                Unit =   dto.Target.Unit,
                Value =    dto.Target.Value,
            },
            Status=HabitStatus.Ongoing,
            IsArchived = false,
            EndDate = dto.EndDate,
            MileStone = dto.MileStone is not null ? new MileStone()
            {
                Current =  0,
                Target =   dto.MileStone.Target,
            }: null,
            CreatedAtUtc = DateTime.UtcNow,
        };

        return habit;
    }


    public static void updateFromDto(this Entities.Habit habit, UpdateHabitDto dto)
    {
        habit.Name = dto.Name;
        habit.Description = dto.Description;
        habit.Type = dto.Type;
        habit.Frequency = new Frequency()
        {
            FrequencyType = dto.Frequency.FrequencyType,
            TimePerPeriod = dto.Frequency.TimePerPeriod,
        };
        habit.Target = new Target()
        {
            Unit =  dto.Target.Unit,
            Value = dto.Target.Value,
        };

        if (dto.MileStone != null)
        {
            habit.MileStone ??= new MileStone();
            habit.MileStone.Target = dto.MileStone.Target;
        }
        
        habit.UpdatedAtUtc = DateTime.UtcNow;

    }


}
