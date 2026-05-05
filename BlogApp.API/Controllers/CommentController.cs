using BlogApp.Application.Comments.Commands.AddComment;
using BlogApp.Application.Comments.Queries.GetCommentsByPost;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlogApp.API.Controllers
{
    [Route("api/comments")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CommentController(IMediator mediator) => _mediator = mediator;

        [HttpGet("post/{postId}")]
        public async Task<IActionResult> GetByPost(Guid postId)
        {
            var result = await _mediator.Send(new GetCommentsByPostQuery(postId));
            return Ok(result);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddComment([FromBody] AddCommentCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
