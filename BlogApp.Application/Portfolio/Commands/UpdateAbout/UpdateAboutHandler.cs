using BlogApp.Application.Common.Interfaces;
using BlogApp.Application.Portfolio.DTOs;
using BlogApp.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.UpdateAbout
{
    public class UpdateAboutHandler : IRequestHandler<UpdateAboutCommand, AboutInfoDto>
    {
        private readonly IUnitOfWork _uow;
        public UpdateAboutHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<AboutInfoDto> Handle(UpdateAboutCommand request, CancellationToken ct)
        {
            var info = new AboutInfo
            {
                FullName = request.FullName,
                AvatarUrl = request.AvatarUrl,
                Bio = request.Bio,
                TitleTags = JsonSerializer.Serialize(request.TitleTags),
                Email = request.Email,
                Phone = request.Phone,
                Location = request.Location,
                GithubUrl = request.GithubUrl,
                LinkedinUrl = request.LinkedinUrl,
                WebsiteUrl = request.WebsiteUrl,
                YearsExperience = request.YearsExperience,
                ProjectsCompleted = request.ProjectsCompleted,
                ClientsSatisfied = request.ClientsSatisfied
            };

            await _uow.About.UpsertAsync(info, ct);
            await _uow.SaveChangesAsync(ct);

            return new AboutInfoDto
            {
                FullName = info.FullName,
                AvatarUrl = info.AvatarUrl,
                Bio = info.Bio,
                TitleTags = request.TitleTags,
                Email = info.Email,
                Phone = info.Phone,
                Location = info.Location,
                GithubUrl = info.GithubUrl,
                LinkedinUrl = info.LinkedinUrl,
                WebsiteUrl = info.WebsiteUrl,
                YearsExperience = info.YearsExperience,
                ProjectsCompleted = info.ProjectsCompleted,
                ClientsSatisfied = info.ClientsSatisfied
            };
        }
    }
}
