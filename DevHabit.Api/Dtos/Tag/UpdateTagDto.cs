namespace DevHabit.Api.Dtos.Tag;

public sealed record UpdateTagDto
{
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
}
