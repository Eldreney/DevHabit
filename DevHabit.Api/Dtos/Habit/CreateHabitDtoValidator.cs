using DevHabit.Api.Enums;
using FluentValidation;

namespace DevHabit.Api.Dtos.Habit;

public sealed class CreateHabitDtoValidator: AbstractValidator<CreateHabitDto>
{

    private static readonly string[] AllowedUnits = [
        "minutes","hours","steps","km","cal","pages","book","tasks","sessions"
    ];
    
    private static readonly string[] AllowedUnitsForBinaryHabits = [
        "tasks","sessions"
    ];
  
    
    
    public CreateHabitDtoValidator()
    {
        RuleFor(habit => habit.Name)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(100)
            .WithMessage("Habit name must be between 3 and 100 characters");

        RuleFor(habit => habit.Description)
            .MaximumLength(500)
            .When(habit => habit.Description is not null)
            .WithMessage("Description cannot exceed 500 characters");

        RuleFor(habit => habit.Type)
            .IsInEnum()
            .WithMessage("invalid habit type");
        
        RuleFor(habit => habit.Frequency.FrequencyType)
            .IsInEnum()
            .WithMessage("invalid frequency period");
        
        RuleFor(habit => habit.Frequency.TimePerPeriod)
            .GreaterThan(0)
            .WithMessage("Frequency period must be greater than zero");
        
        RuleFor(habit=>habit.Target.Value)
            .GreaterThan(0)
            .WithMessage("Target value must be greater than zero");
            
        RuleFor(habit => habit.Target.Unit)
            .NotEmpty()
            .Must(unit => AllowedUnits.Contains(
                unit,
                StringComparer.OrdinalIgnoreCase))
            .WithMessage("Invalid unit");
        
        
        RuleFor(habit => habit.EndDate)
            .Must(date=> date is null || date.Value > DateOnly.FromDateTime(DateTime.Now))
            .WithMessage("End date must not be in the future");


        When(habit => habit.MileStone is not null, () => 
            RuleFor(habit => habit.MileStone!.Target)
                .GreaterThan(0)
                .WithMessage("Target must be greater than zero")

        );
        
        RuleFor(habit => habit.Target.Unit)
            .Must((dto,unit)=>IsTargetUnitCompatibleWithType(dto.Type, unit))
            .WithMessage("Target units must be compatible with this type");

    }

    private static bool IsTargetUnitCompatibleWithType(HabitType type, string unit)
        =>
            type switch
            {
                HabitType.Binary =>
                    AllowedUnitsForBinaryHabits.Contains(
                        unit,
                        StringComparer.OrdinalIgnoreCase),

                HabitType.Measurable =>
                    AllowedUnits.Contains(
                        unit,
                        StringComparer.OrdinalIgnoreCase),

                _ => false
            };



}
