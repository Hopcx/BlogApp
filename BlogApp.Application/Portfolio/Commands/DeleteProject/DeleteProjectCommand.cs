using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.DeleteProject
{
    public record DeleteProjectCommand(Guid Id) : IRequest<bool>;
}
