using BlogApp.Application.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Categories.Queries.GetCategoriesTree
{
    public class GetCategoriesTreeHandler : IRequestHandler<GetCategoriesTreeQuery, List<CategoryTreeDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetCategoriesTreeHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<List<CategoryTreeDto>> Handle(
            GetCategoriesTreeQuery request, CancellationToken ct)
        {
            var roots = await _uow.Categories.GetRootsWithChildrenAsync(ct);

            return roots.Select(c => new CategoryTreeDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                SortOrder = c.SortOrder,
                Children = c.Children.Select(child => new CategoryTreeDto
                {
                    Id = child.Id,
                    Name = child.Name,
                    Slug = child.Slug,
                    Description = child.Description,
                    SortOrder = child.SortOrder
                }).ToList()
            }).ToList();
        }
    }
}
