using BlogApp.Application.Posts.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Posts.Commands.UpdatePost
{
    public record UpdatePostCommand(
        Guid Id,
        string Title,
        string Content,
        string? Excerpt,
        string? ThumbnailUrl,
        string Status,
        List<string> TagNames,
        List<Guid> CategoryIds
    ) : IRequest<PostDto>;
}
