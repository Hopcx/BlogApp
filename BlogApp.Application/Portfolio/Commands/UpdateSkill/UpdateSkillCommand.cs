using BlogApp.Application.Portfolio.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.UpdateSkill
{
    public record UpdateSkillCommand(
    Guid Id,
    string Name,
    string? IconUrl,
    string Category,
    int SortOrder
) : IRequest<SkillDto>;
}
