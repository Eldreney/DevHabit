using DevHabit.Api.Database;
using DevHabit.Api.Dtos.Tag;
using DevHabit.Api.Entities;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace DevHabit.Api.Controllers;


[Route("tags")]
[ApiController]

public class TagsController(ApplicationDbContext dbContext) : ControllerBase
{

    [HttpGet]
    public async Task<ActionResult<TagsCollectionDto<List<TagDto>>>> GetTags()
    {
        List<TagDto> tags = await dbContext
            .Tags
            .Select(TagQueries.ProjectToDto())
            .ToListAsync();
        
        var tagsCollectionDto = new TagsCollectionDto<List<TagDto>>()
        {
            Data = tags
        };
        
        return Ok(tagsCollectionDto);
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<TagDto>> GetTag(string id)
    {
        TagDto? tag = await dbContext.Tags.Where(t => t.Id == id)
            .Select(TagQueries.ProjectToDto())
            .FirstOrDefaultAsync();
        
        if (tag is null)
        {
            return NotFound();
        }

        return Ok(tag);
    }

    [HttpPost]
    public async Task<ActionResult<TagDto>> CreateTag([FromBody] CreateTagDto createTagDto,
        [FromServices]IValidator<CreateTagDto>  validator,
        ProblemDetailsFactory detailsFactory)
    { 
       ValidationResult validationResult= await validator.ValidateAsync(createTagDto);
       if (!validationResult.IsValid)
       {
         ProblemDetails problem = detailsFactory.CreateProblemDetails(HttpContext,StatusCodes.Status400BadRequest);
         problem.Extensions.Add("errors",validationResult.ToDictionary());
         return BadRequest(problem);
         
       }

       Tag tag = createTagDto.ToEntity();

        if (await dbContext.Tags.AnyAsync(t => t.Name == tag.Name))
        {
            return Conflict($"the tag {tag.Name} already exists");
        }

        dbContext.Tags.Add(tag);
        await dbContext.SaveChangesAsync();
        TagDto tagDto = tag.ToDto();
        return CreatedAtAction(nameof(GetTag), new { id = tagDto.Id }, tagDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateTag(string id, [FromBody] UpdateTagDto updateTagDto)
    {
        Tag? tag = await dbContext.Tags.FirstOrDefaultAsync(t => t.Id == id);
        if (tag is null)
        {
            return NotFound();
        }

        tag.UpdateFromDto(updateTagDto);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTag(string id)
    {
        Tag? tag = await dbContext.Tags.FirstOrDefaultAsync(t => t.Id == id);
        if (tag is null)
        {
            return NotFound();  
        }
        dbContext.Tags.Remove(tag);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }




}
