namespace DevHabit.Api.Dtos.Tag;


public sealed record TagsCollectionDto<T>
{
    public required T Data { get; init; } 
}



public sealed record TagDto
{
    public required string Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
