using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.DeleteExperience
{
    public record DeleteExperienceCommand(Guid Id) : IRequest<bool>;
}
