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

namespace BlogApp.Application.Portfolio.Commands.CreateProject
{
    public class CreateProjectHandler : IRequestHandler<CreateProjectCommand, ProjectDto>
    {
        private readonly IUnitOfWork _uow;
        public CreateProjectHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<ProjectDto> Handle(CreateProjectCommand request, CancellationToken ct)
        {
            var project = new Project
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                ShortDescription = request.ShortDescription,
                ImageUrl = request.ImageUrl,
                LiveUrl = request.LiveUrl,
                GithubUrl = request.GithubUrl,
                Tags = JsonSerializer.Serialize(request.Tags),
                IsFeatured = request.IsFeatured,
                SortOrder = request.SortOrder
            };

            await _uow.Projects.AddAsync(project, ct);
            await _uow.SaveChangesAsync(ct);

            return new ProjectDto
            {
                Id = project.Id,
                Title = project.Title,
                Description = project.Description,
                ShortDescription = project.ShortDescription,
                ImageUrl = project.ImageUrl,
                LiveUrl = project.LiveUrl,
                GithubUrl = project.GithubUrl,
                Tags = request.Tags,
                IsFeatured = project.IsFeatured,
                SortOrder = project.SortOrder
            };
        }
    }
}
