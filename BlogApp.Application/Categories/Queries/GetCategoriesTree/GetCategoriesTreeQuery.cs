using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Categories.Queries.GetCategoriesTree
{
    public record GetCategoriesTreeQuery : IRequest<List<CategoryTreeDto>>;

    public class CategoryTreeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int SortOrder { get; set; }
        public List<CategoryTreeDto> Children { get; set; } = new();
    }
}
