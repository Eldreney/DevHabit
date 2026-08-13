namespace DevHabit.Api.Dtos.Tag;

public sealed record CreateTagDto
{
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
}

