using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Posts.Commands.DeletePost
{
    public record DeletePostCommand(Guid Id) : IRequest<bool>;
}
