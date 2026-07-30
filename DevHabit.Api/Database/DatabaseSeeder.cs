using DevHabit.Api.Entities;
using DevHabit.Api.Enums;
using Microsoft.EntityFrameworkCore;

namespace DevHabit.Api.Database;

public static class DatabaseSeeder
{
    public static async Task SeedDataAsync(
        this WebApplication app,
        CancellationToken cancellationToken = default)
    {
        await using AsyncServiceScope scope =
            app.Services.CreateAsyncScope();

        ApplicationDbContext dbContext =
            scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        DbSet<Habit> habits = dbContext.Set<Habit>();

        string[] seedIds =
        [
            "11111111-1111-1111-1111-111111111111",
            "22222222-2222-2222-2222-222222222222",
            "33333333-3333-3333-3333-333333333333",
            "44444444-4444-4444-4444-444444444444",
            "55555555-5555-5555-5555-555555555555"
        ];

        HashSet<string> existingIds = await habits
            .Where(habit => seedIds.Contains(habit.Id))
            .Select(habit => habit.Id)
            .ToHashSetAsync(cancellationToken);

        DateTime now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(now);

        List<Habit> seedHabits =
        [
            new Habit
            {
                Id = seedIds[0],
                Name = "Drink Water",
                Description = "Drink at least two litres of water every day.",
                Type = HabitType.Measurable,

                Frequency = new Frequency
                {
                    FrequencyType = FrequencyType.Daily,
                    TimePerPeriod = 1
                },

                Target = new Target
                {
                    Value = 2000,
                    Unit = "ml"
                },

                Status = HabitStatus.Ongoing,
                IsArchived = false,
                EndDate = today.AddMonths(3),

                MileStone = new MileStone
                {
                    Target = 30,
                    Current = 5
                },

                CreatedAtUtc = now.AddDays(-5),
                UpdatedAtUtc = now,
                LastCompletedAtUtc = now.AddDays(-1)
            },

            new Habit
            {
                Id = seedIds[1],
                Name = "Read Every Day",
                Description = "Read at least twenty pages from a book.",
                Type = HabitType.Measurable,

                Frequency = new Frequency
                {
                    FrequencyType = FrequencyType.Daily,
                    TimePerPeriod = 1
                },

                Target = new Target
                {
                    Value = 20,
                    Unit = "pages"
                },

                Status = HabitStatus.Ongoing,
                IsArchived = false,
                EndDate = today.AddMonths(2),

                MileStone = new MileStone
                {
                    Target = 60,
                    Current = 12
                },

                CreatedAtUtc = now.AddDays(-12),
                UpdatedAtUtc = now.AddDays(-1),
                LastCompletedAtUtc = now.AddDays(-1)
            },

            new Habit
            {
                Id = seedIds[2],
                Name = "Strength Training",
                Description = "Complete three strength-training sessions each week.",
                Type = HabitType.Measurable,

                Frequency = new Frequency
                {
                    FrequencyType = FrequencyType.Weekly,
                    TimePerPeriod = 3
                },

                Target = new Target
                {
                    Value = 45,
                    Unit = "minutes"
                },

                Status = HabitStatus.Ongoing,
                IsArchived = false,
                EndDate = today.AddMonths(6),

                MileStone = new MileStone
                {
                    Target = 24,
                    Current = 4
                },

                CreatedAtUtc = now.AddDays(-14),
                UpdatedAtUtc = now.AddDays(-2),
                LastCompletedAtUtc = now.AddDays(-2)
            },

            new Habit
            {
                Id = seedIds[3],
                Name = "Morning Meditation",
                Description = "Complete one meditation session every morning.",
                Type = HabitType.Binary,

                Frequency = new Frequency
                {
                    FrequencyType = FrequencyType.Daily,
                    TimePerPeriod = 1
                },

                Target = new Target
                {
                    Value = 1,
                    Unit = "session"
                },

                Status = HabitStatus.Ongoing,
                IsArchived = false,
                EndDate = today.AddMonths(1),

                MileStone = new MileStone
                {
                    Target = 30,
                    Current = 8
                },

                CreatedAtUtc = now.AddDays(-8),
                UpdatedAtUtc = now,
                LastCompletedAtUtc = now
            },

            new Habit
            {
                Id = seedIds[4],
                Name = "Complete EF Core Course",
                Description = "Finish the introductory EF Core course.",
                Type = HabitType.Binary,

                Frequency = new Frequency
                {
                    FrequencyType = FrequencyType.Weekly,
                    TimePerPeriod = 1
                },

                Target = new Target
                {
                    Value = 1,
                    Unit = "course"
                },

                Status = HabitStatus.Completed,
                IsArchived = true,
                EndDate = today.AddDays(-3),

                MileStone = new MileStone
                {
                    Target = 1,
                    Current = 1
                },

                CreatedAtUtc = now.AddMonths(-1),
                UpdatedAtUtc = now.AddDays(-3),
                LastCompletedAtUtc = now.AddDays(-3)
            }
        ];

        var missingHabits = seedHabits
            .Where(habit => !existingIds.Contains(habit.Id))
            .ToList();

        if (missingHabits.Count == 0)
        {
            return;
        }

        await habits.AddRangeAsync(missingHabits, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
