using BlogApp.Application.Portfolio.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.UpdateProject
{
    public record UpdateProjectCommand(
    Guid Id,
    string Title,
    string Description,
    string? ShortDescription,
    string? ImageUrl,
    string? LiveUrl,
    string? GithubUrl,
    List<string> Tags,
    bool IsFeatured,
    int SortOrder
) : IRequest<ProjectDto>;
}
