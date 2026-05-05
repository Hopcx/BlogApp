using BlogApp.Application.Comments.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Comments.Queries.GetCommentsByPost
{
    public record GetCommentsByPostQuery(Guid PostId) : IRequest<List<CommentDto>>;
}
