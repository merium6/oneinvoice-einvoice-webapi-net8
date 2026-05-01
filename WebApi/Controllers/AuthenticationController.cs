using Application.Features.Authentication.Commands.ForgetPassword;
using Application.Features.Authentication.Commands.Login;
using Application.Features.Authentication.Commands.ResetPassword;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthenticationController : BaseController
{
    private readonly IMediator _mediator;

    public AuthenticationController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// User Login
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginCommand command) =>
        HandleResult(await _mediator.Send(command));

    ///// <summary>
    ///// User Registration
    ///// </summary>
    //[HttpPost("register")]
    //[ProducesResponseType(StatusCodes.Status201Created)]
    //[ProducesResponseType(StatusCodes.Status400BadRequest)]
    //public async Task<IActionResult> Register([FromBody] RegisterCommand command) =>
    //    HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);

    ///// <summary>
    ///// Forgot Password
    ///// </summary>
    [HttpPost("forgot-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgetPasswordCommand command) =>
        HandleResult(await _mediator.Send(command));

    ///// <summary>
    ///// Reset Password
    ///// </summary>
    [HttpPost("reset-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command) =>
        HandleResult(await _mediator.Send(command));

    ///// <summary>
    ///// Refresh JWT Token
    ///// </summary>
    //[HttpPost("refresh-token")]
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status400BadRequest)]
    //public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command) =>
    //    HandleResult(await _mediator.Send(command));
}