using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserApiCQRS.application.User.Requests.Queries;

namespace UserApiCQRS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("getUser/{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _mediator.Send(new GetUserRequest
            {
                UserId = id
            });

            return Ok(user);           
        }

        [HttpGet("error")]
        public IActionResult GetError()
        {
            throw new Exception("This is a test exception.");
        }
    }
}