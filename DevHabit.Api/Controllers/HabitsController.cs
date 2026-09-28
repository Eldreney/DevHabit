using System.Linq.Expressions;
using DevHabit.Api.Database;
using DevHabit.Api.Dtos.Habit;
using DevHabit.Api.Entities;
using DevHabit.Api.Enums;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevHabit.Api.Controllers;

    [Route("habits")]
    [ApiController]
    public sealed class HabitsController(ApplicationDbContext dbContext) : ControllerBase
    {


        [HttpGet]
        public async Task<ActionResult<HabitCollectionDto<List<HabitDto>>>> GetHabits(
            [FromQuery] HabitQueryParams  habitQueryParams
           )
        {

            habitQueryParams.search = habitQueryParams.search?.Trim();
            
            IQueryable<Habit> query = dbContext.Habits.AsNoTracking();
            
            if (!string.IsNullOrWhiteSpace(habitQueryParams.search))
            {
                string searchPattern = $"%{habitQueryParams.search}%";
                query = query.Where(h => 
                    EF.Functions.Like(h.Name, searchPattern) || 
                    h.Description != null && EF.Functions.Like(h.Description, searchPattern)
                );
            }
            
            if (habitQueryParams.habitType.HasValue)
            {
                query = query.Where(h => h.Type == habitQueryParams.habitType.Value);
            }

            if (habitQueryParams.habitStatus.HasValue)
            {
                query = query.Where(h => h.Status == habitQueryParams.habitStatus.Value);
            }
            
            List<HabitDto> habits = await query
                .Select(HabitQueries.ProjectToDto())
                .ToListAsync();

            return Ok(new HabitCollectionDto<List<HabitDto>>
            {
                Data = habits
            });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HabitDto>> GetHabit(string id)
        {
            HabitwithTagsDto? habit = await dbContext
                .Habits
                .Where(habit=>habit.Id == id)
                .Select(HabitQueries.ProjectToHabitWitTagDto())
                .FirstOrDefaultAsync();

            if (habit == null)
            {
                return NotFound();
            }

            return Ok(habit);
        }

        [HttpPost]
        public async Task<ActionResult<HabitDto>> CreateHabit([FromBody] CreateHabitDto createHabitDto,
            IValidator<CreateHabitDto> validator)
        {
            await  validator.ValidateAndThrowAsync(createHabitDto);
            Habit habit = createHabitDto.ToEntity();
            dbContext.Habits.Add(habit);
            await dbContext.SaveChangesAsync();
            HabitDto habitDto = habit.ToDto();
            return CreatedAtAction(nameof(GetHabit), new {id  = habit.Id}, habitDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<HabitDto>> UpdateHabit(string id,[FromBody]UpdateHabitDto  updateHabitDto)
        {
            Habit? habit = await dbContext.Habits.FirstOrDefaultAsync(h => h.Id == id);

            if (habit is null)
            {
                return NotFound();
            }

            habit.updateFromDto(updateHabitDto);
            await  dbContext.SaveChangesAsync();
            
            return NoContent();
        }
        
        [HttpPatch("{id}")]
        public async Task<ActionResult> PatchHabit(string id,[FromBody] JsonPatchDocument<HabitDto> patchDocument)
        { 
            Habit? habit = await dbContext.Habits.FirstOrDefaultAsync(h => h.Id == id);

            if (habit is null)
            {
                return NotFound();
            }
            
            HabitDto habitDto = habit.ToDto();
            patchDocument.ApplyTo(habitDto,ModelState);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            habit.Name = habitDto.Name;
            habit.Description = habitDto.Description;
            habit.UpdatedAtUtc = DateTime.UtcNow;
            await dbContext.SaveChangesAsync();

            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteHabit(string id)
        {
            Habit? habit = await dbContext.Habits.FirstOrDefaultAsync(h => h.Id == id);

            if (habit is null)
            {
                return NotFound();
            }

            dbContext.Habits.Remove(habit);
            await dbContext.SaveChangesAsync();
            return NoContent();
        }

    }

