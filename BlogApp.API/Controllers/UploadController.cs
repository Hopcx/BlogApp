using BlogApp.Application.Files.Commands.UploadFile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlogApp.API.Controllers
{
    [ApiController]
    [Route("api/upload")]
    [Authorize]
    public class UploadController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UploadController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("image")]
        [RequestSizeLimit(5 * 1024 * 1024)] // 5MB limit
        public async Task<IActionResult> UploadImage(
            IFormFile file,
            CancellationToken ct)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Vui lòng chọn file" });

            using var stream = file.OpenReadStream();

            var result = await _mediator.Send(new UploadFileCommand(
                stream,
                file.FileName,
                file.ContentType), ct);

            return Ok(result);
        }

        [HttpPost("avatar")]
        [RequestSizeLimit(2 * 1024 * 1024)] // 2MB limit cho avatar
        public async Task<IActionResult> UploadAvatar(
            IFormFile file,
            CancellationToken ct)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Vui lòng chọn file" });

            using var stream = file.OpenReadStream();

            // Đánh dấu là avatar để lưu vào subfolder avatars
            var contentType = file.ContentType.Contains("image")
                ? "avatar/" + file.ContentType
                : file.ContentType;

            var result = await _mediator.Send(new UploadFileCommand(
                stream,
                file.FileName,
                contentType), ct);

            return Ok(result);
        }
    }
}
