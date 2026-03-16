using Application.Commands;
using Application.Common;
using Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController :  ControllerBase
    {
        private readonly IMediator _mediator;
        public AccountController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]
        public async Task<IActionResult> Registration(RegisterUserRequest registerUser)
        {
            if (string.IsNullOrWhiteSpace(registerUser.PhoneNumber) && string.IsNullOrWhiteSpace(registerUser.Email))
            {
                return BadRequest("Email and PhoneNumber is null");
            }
            if (registerUser.Password != registerUser.ConfirmPassword)
            {
                return BadRequest("The password does not match the password confirmation");
            }

            var res = await _mediator.Send(new RegisterUserCommand(registerUser.Email,registerUser.PhoneNumber,registerUser.Password));

            if (!res.IsSuccess)
            {
                return BadRequest(res.Errors);
            }

            return Ok(res.Data);
        }
    }
}
