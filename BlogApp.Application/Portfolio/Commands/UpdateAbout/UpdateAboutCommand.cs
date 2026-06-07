using BlogApp.Application.Portfolio.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.UpdateAbout
{
    public record UpdateAboutCommand(
    string FullName,
    string? AvatarUrl,
    string Bio,
    List<string> TitleTags,
    string? Email,
    string? Phone,
    string? Location,
    string? GithubUrl,
    string? LinkedinUrl,
    string? WebsiteUrl,
    int YearsExperience,
    int ProjectsCompleted,
    int ClientsSatisfied
) : IRequest<AboutInfoDto>;
}
