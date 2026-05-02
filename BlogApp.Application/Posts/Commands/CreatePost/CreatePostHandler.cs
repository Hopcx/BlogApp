using BlogApp.Application.Common.Interfaces;
using BlogApp.Application.Posts.DTOs;
using BlogApp.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Posts.Commands.CreatePost
{
    public class CreatePostHandler : IRequestHandler<CreatePostCommand, PostDto>
    {
        private readonly IUnitOfWork _uow;
        private readonly ISlugGenerator _slugGenerator;

        public CreatePostHandler(IUnitOfWork uow, ISlugGenerator slugGenerator)
        {
            _uow = uow;
            _slugGenerator = slugGenerator;
        }

        public async Task<PostDto> Handle(CreatePostCommand request, CancellationToken ct)
        {
            // Tạo slug unique
            var baseSlug = _slugGenerator.Generate(request.Title);
            var slug = baseSlug;
            var count = 1;
            while (await _uow.Posts.SlugExistsAsync(slug, ct))
                slug = $"{baseSlug}-{count++}";

            var post = new Post
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Slug = slug,
                Content = request.Content,
                Excerpt = request.Excerpt,
                ThumbnailUrl = request.ThumbnailUrl,
                Status = request.Status,
                AuthorId = request.AuthorId,
                PublishedAt = request.Status == "Published" ? DateTime.UtcNow : null
            };

            // Gán Tags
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
                            Slug = _slugGenerator.Generate(name)
                        };
                        await _uow.Tags.AddAsync(tag, ct);
                    }
                    post.PostTags.Add(new PostTag { PostId = post.Id, TagId = tag.Id });
                }
            }

            // Gán Categories
            foreach (var catId in request.CategoryIds)
                post.PostCategories.Add(new PostCategory { PostId = post.Id, CategoryId = catId });

            await _uow.Posts.AddAsync(post, ct);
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
                Tags = request.TagNames,
                Categories = new List<string>()
            };
        }
    }
}
