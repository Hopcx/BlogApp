using BlogApp.Application.Common.Interfaces;
using BlogApp.Application.Posts.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Posts.Queries.GetPosts
{
    public class GetPostsHandler : IRequestHandler<GetPostsQuery, PagedResult<PostDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetPostsHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<PagedResult<PostDto>> Handle(GetPostsQuery request, CancellationToken ct)
        {
            var (items, total) = await _uow.Posts.GetPagedAsync(
                request.Page,
                request.PageSize,
                request.Status,
                request.Search,      
                request.CategoryId,  
                request.Tag,  
                request.AuthorId,
                ct);

            var dtos = items.Select(p => new PostDto
            {
                Id = p.Id,
                Title = p.Title,
                Slug = p.Slug,
                Excerpt = p.Excerpt,
                Status = p.Status,
                ThumbnailUrl = p.ThumbnailUrl,
                ViewCount = p.ViewCount,
                CreatedAt = p.CreatedAt,
                PublishedAt = p.PublishedAt,
                Author = new AuthorDto
                {
                    Id = p.Author.Id,
                    Username = p.Author.Username,
                    DisplayName = p.Author.DisplayName,
                    AvatarUrl = p.Author.AvatarUrl
                },
                Tags = p.PostTags.Select(pt => pt.Tag.Name).ToList(),
                Categories = p.PostCategories.Select(pc => pc.Category.Name).ToList()
            });

            return new PagedResult<PostDto>
            {
                Items = dtos,
                Total = total,
                Page = request.Page,
                PageSize = request.PageSize
            };
        }
    }
}
