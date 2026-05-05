using BlogApp.Application.Comments.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Comments.Commands.AddComment
{
    public record AddCommentCommand(
        Guid PostId,
        Guid AuthorId,
        string Content,
        Guid? ParentId
    ) : IRequest<CommentDto>;
}
