namespace DevHabit.Api.Dtos.Tag;

public static class TagMapping
{

    public static Entities.Tag ToEntity(this CreateTagDto createTagDto)
    {
        Entities.Tag tag = new()
        { 
            Id = $"t_{Guid.CreateVersion7()}",
            Name =  createTagDto.Name,
            Description =  createTagDto.Description,
            CreatedAt = DateTime.UtcNow,
        };
        
        return tag;
    }


    public static TagDto ToDto(this Entities.Tag tag) =>
        new TagDto()
        {
            Id = tag.Id,
            Name = tag.Name,
            Description = tag.Description,
            CreatedAt = tag.CreatedAt,
            UpdatedAt =  tag.UpdatedAt,
        };


    public static void UpdateFromDto(this Entities.Tag tag, UpdateTagDto updateTagDto)
    {
        tag.Name = updateTagDto.Name;
        tag.Description = updateTagDto.Description;
        tag.UpdatedAt = DateTime.UtcNow;
    }

}
