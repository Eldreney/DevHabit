using DevHabit.Api.Database;
using DevHabit.Api.Dtos.HabitTag;
using DevHabit.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevHabit.Api.Controllers;


[Route("habit/{habitId}/tags")]
[ApiController]
public sealed class HabitTagController(ApplicationDbContext dbContext): ControllerBase
{
    
    [HttpPut]
    public async Task<ActionResult> UpsertHabitTags(string habitId,UpsertHabitTagDto upsertHabitTagDto)
    {
        Habit? habit = await dbContext.Habits
            .Include(h => h.HabitTags)
            .FirstOrDefaultAsync(h => h.Id == habitId);

        if (habit is null)
        {
            return NotFound();
        }

        var currentTagIds = habit.HabitTags.Select(ht => ht.TagId).ToHashSet();
    
        if (currentTagIds.SetEquals(upsertHabitTagDto.tagIds))
        {
            return NoContent();
        }
        
        List<string> existingTagIds = await dbContext.Tags
            .Where(t => upsertHabitTagDto.tagIds.Contains(t.Id))
            .Select(t => t.Id)
            .ToListAsync();
        
        if (existingTagIds.Count != upsertHabitTagDto.tagIds.Count)
        {
            return BadRequest("One or more tag Ids is invalid");
        }
        
        var tagsToRemove = habit.HabitTags
            .Where(ht => !upsertHabitTagDto.tagIds.Contains(ht.TagId))
            .ToList(); 
        
        foreach (HabitTag tagToRemove in tagsToRemove)
        {
            habit.HabitTags.Remove(tagToRemove);
        }
        
        IEnumerable<string> tagIdsToAdd = upsertHabitTagDto.tagIds.Except(currentTagIds);
    
        foreach (string tagId in tagIdsToAdd)
        {
            habit.HabitTags.Add(new HabitTag
            {
                HabitId = habit.Id,
                TagId = tagId,
                CreatedAt = DateTime.UtcNow
            });
        }

        await dbContext.SaveChangesAsync();
        return NoContent();

    }
    
    [HttpDelete]
    public async Task<ActionResult> DeleteHabitTag(string habitId, string tagId)
    {
        HabitTag? habitTag = await dbContext.HabitTags
            .SingleOrDefaultAsync(ht => ht.HabitId == habitId && ht.TagId == tagId);
        if (habitTag is null)
        {
            return NotFound();
        }
        dbContext.HabitTags.Remove(habitTag);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }




}
