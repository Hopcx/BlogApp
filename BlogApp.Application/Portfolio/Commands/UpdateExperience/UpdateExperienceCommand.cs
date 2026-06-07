using BlogApp.Application.Portfolio.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.UpdateExperience
{
    public record UpdateExperienceCommand(
    Guid Id,
    string Title,
    string Company,
    string? CompanyUrl,
    string Period,
    string? Location,
    List<string> Bullets,
    bool IsCurrent,
    int SortOrder
) : IRequest<ExperienceDto>;
}
