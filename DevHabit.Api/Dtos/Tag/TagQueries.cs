using System.Linq.Expressions;
using DevHabit.Api.Dtos.Habit;

namespace DevHabit.Api.Dtos.Tag;

internal static class TagQueries
{
    public static Expression<Func<Entities.Tag, TagDto>> ProjectToDto()
        => Tag => new TagDto()
        {
            Id = Tag.Id,
            Name = Tag.Name,
            Description =  Tag.Description,
            CreatedAt = Tag.CreatedAt,
            UpdatedAt = Tag.UpdatedAt,
        };
    
}
