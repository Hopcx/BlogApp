using BlogApp.Application.Portfolio.Queries;
using MediatR;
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

        // GET api/portfolio — lấy toàn bộ data portfolio
        [HttpGet]
        public async Task<IActionResult> GetPortfolio()
        {
            var result = await _mediator.Send(new GetPortfolioQuery());
            return Ok(result);
        }
    }
}
