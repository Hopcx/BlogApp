using BlogApp.Application.Portfolio.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.CreateSkill
{
    public record CreateSkillCommand(
     string Name,
     string? IconUrl,
     string Category,
     int SortOrder
 ) : IRequest<SkillDto>;
}
