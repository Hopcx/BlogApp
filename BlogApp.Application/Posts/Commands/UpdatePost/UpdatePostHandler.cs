using BlogApp.Application.Common.Interfaces;
using BlogApp.Application.Posts.DTOs;
using BlogApp.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Posts.Commands.UpdatePost
{
    public class UpdatePostHandler : IRequestHandler<UpdatePostCommand, PostDto>
    {
        private readonly IUnitOfWork _uow;
        private readonly ISlugGenerator _slug;

        public UpdatePostHandler(IUnitOfWork uow, ISlugGenerator slug)
        {
            _uow = uow;
            _slug = slug;
        }

        public async Task<PostDto> Handle(UpdatePostCommand request, CancellationToken ct)
        {
            var post = await _uow.Posts.GetByIdAsync(request.Id, ct)
                ?? throw new Exception("Post not found.");

            // Cập nhật slug nếu title thay đổi
            if (post.Title != request.Title)
            {
                var baseSlug = _slug.Generate(request.Title);
                var newSlug = baseSlug;
                var count = 1;
                while (await _uow.Posts.SlugExistsAsync(newSlug, ct) && newSlug != post.Slug)
                    newSlug = $"{baseSlug}-{count++}";
                post.Slug = newSlug;
            }

            post.Title = request.Title;
            post.Content = request.Content;
            post.Excerpt = request.Excerpt;
            post.ThumbnailUrl = request.ThumbnailUrl;
            post.UpdatedAt = DateTime.UtcNow;

            // Cập nhật status + publishedAt
            if (post.Status != "Published" && request.Status == "Published")
                post.PublishedAt = DateTime.UtcNow;
            post.Status = request.Status;

            // Reset Tags
            post.PostTags.Clear();
            if (request.TagNames.Any())
            {
                var existingTags = (await _uow.Tags.GetByNamesAsync(request.TagNames, ct)).ToList();
                foreach (var name in request.TagNames)
                {
                    var tag = existingTags.FirstOrDefault(t => t.Name == name);
                    if (tag == null)
                    {
                        tag = new Tag
                        {
                            Id = Guid.NewGuid(),
                            Name = name,
                            Slug = _slug.Generate(name)
                        };
                        await _uow.Tags.AddAsync(tag, ct);
                    }
                    post.PostTags.Add(new PostTag { PostId = post.Id, TagId = tag.Id });
                }
            }

            // Reset Categories
            post.PostCategories.Clear();
            foreach (var catId in request.CategoryIds)
                post.PostCategories.Add(new PostCategory { PostId = post.Id, CategoryId = catId });

            _uow.Posts.Update(post);
            await _uow.SaveChangesAsync(ct);

            return new PostDto
            {
                Id = post.Id,
                Title = post.Title,
                Slug = post.Slug,
                Content = post.Content,
                Excerpt = post.Excerpt,
                Status = post.Status,
                CreatedAt = post.CreatedAt,
                UpdatedAt = post.UpdatedAt,
                Tags = request.TagNames,
                Categories = new List<string>()
            };
        }
    }
}
