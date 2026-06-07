using BlogApp.Application.Portfolio.Commands.CreateExperience;
using BlogApp.Application.Portfolio.Commands.CreateProject;
using BlogApp.Application.Portfolio.Commands.CreateSkill;
using BlogApp.Application.Portfolio.Commands.DeleteExperience;
using BlogApp.Application.Portfolio.Commands.DeleteProject;
using BlogApp.Application.Portfolio.Commands.DeleteSkill;
using BlogApp.Application.Portfolio.Commands.UpdateAbout;
using BlogApp.Application.Portfolio.Commands.UpdateExperience;
using BlogApp.Application.Portfolio.Commands.UpdateProject;
using BlogApp.Application.Portfolio.Commands.UpdateSkill;
using BlogApp.Application.Portfolio.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlogApp.API.Controllers
{
    [ApiController]
    [Route("api/portfolio")]
    public class PortfolioController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PortfolioController(IMediator mediator) => _mediator = mediator;

        // GET — Public
        [HttpGet]
        public async Task<IActionResult> GetPortfolio()
        {
            var result = await _mediator.Send(new GetPortfolioQuery());
            return Ok(result);
        }

        // ===== ABOUT =====
        [HttpPut("about")]
        [Authorize]
        public async Task<IActionResult> UpdateAbout([FromBody] UpdateAboutCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        // ===== PROJECTS =====
        [HttpPost("projects")]
        [Authorize]
        public async Task<IActionResult> CreateProject([FromBody] CreateProjectCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("projects/{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateProject(Guid id, [FromBody] UpdateProjectCommand command)
        {
            var result = await _mediator.Send(command with { Id = id });
            return Ok(result);
        }

        [HttpDelete("projects/{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteProject(Guid id)
        {
            await _mediator.Send(new DeleteProjectCommand(id));
            return NoContent();
        }

        // ===== EXPERIENCES =====
        [HttpPost("experiences")]
        [Authorize]
        public async Task<IActionResult> CreateExperience([FromBody] CreateExperienceCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("experiences/{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateExperience(Guid id, [FromBody] UpdateExperienceCommand command)
        {
            var result = await _mediator.Send(command with { Id = id });
            return Ok(result);
        }

        [HttpDelete("experiences/{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteExperience(Guid id)
        {
            await _mediator.Send(new DeleteExperienceCommand(id));
            return NoContent();
        }

        // ===== SKILLS =====
        [HttpPost("skills")]
        [Authorize]
        public async Task<IActionResult> CreateSkill([FromBody] CreateSkillCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("skills/{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateSkill(Guid id, [FromBody] UpdateSkillCommand command)
        {
            var result = await _mediator.Send(command with { Id = id });
            return Ok(result);
        }

        [HttpDelete("skills/{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteSkill(Guid id)
        {
            await _mediator.Send(new DeleteSkillCommand(id));
            return NoContent();
        }
    }
}
