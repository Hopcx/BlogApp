using BlogApp.Application.Common.Interfaces;
using BlogApp.Application.Posts.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Posts.Queries.GetPostBySlug
{
    public class GetPostBySlugHandler : IRequestHandler<GetPostBySlugQuery, PostDto>
    {
        private readonly IUnitOfWork _uow;

        public GetPostBySlugHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<PostDto> Handle(GetPostBySlugQuery request, CancellationToken ct)
        {
            var post = await _uow.Posts.GetBySlugAsync(request.Slug, ct)
                ?? throw new Exception($"Post '{request.Slug}' not found.");

            return new PostDto
            {
                Id = post.Id,
                Title = post.Title,
                Slug = post.Slug,
                Excerpt = post.Excerpt,
                Content = post.Content,
                Status = post.Status,
                ThumbnailUrl = post.ThumbnailUrl,
                ViewCount = post.ViewCount,
                CreatedAt = post.CreatedAt,
                PublishedAt = post.PublishedAt,
                Author = new AuthorDto
                {
                    Id = post.Author.Id,
                    Username = post.Author.Username,
                    DisplayName = post.Author.DisplayName,
                    AvatarUrl = post.Author.AvatarUrl
                },
                Tags = post.PostTags.Select(pt => pt.Tag.Name).ToList(),
                Categories = post.PostCategories.Select(pc => pc.Category.Name).ToList()
            };
        }
    }
}
