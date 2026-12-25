using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using PlayverseArena.Application.DTOs;
using PlayverseArena.Application.Interfaces.Services;

namespace PlayverseArena.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService, IJWTHandlerService jwtHandlerService, IValidator<AuthDto> validator) : ControllerBase
    {
        private readonly IAuthService _authService = authService;
        private readonly IJWTHandlerService _jwtHandlerService = jwtHandlerService;
        private readonly IValidator<AuthDto> _validator = validator;

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthDto authDto)
        {
            var validationResult = await _validator.ValidateAsync(authDto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .Select(e => new
                    {
                        Field = e.PropertyName,
                        Message = e.ErrorMessage
                    });

                return BadRequest(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Validation failed.",
                    Data = errors,
                    StatusCode = StatusCodes.Status400BadRequest
                });
            }

            var result = await _authService.CheckUser(authDto.Email, authDto.Password);
            if (!result.IsSuccess)
            {
                return Unauthorized(new ApiResponseDto<string>
                {
                    Success = false,
                    Message = "Invalid email or password.",
                    Data = string.Empty,
                    StatusCode = StatusCodes.Status401Unauthorized
                });
            }


            var tokenResult = _jwtHandlerService.GenerateToken(result.Value);
            if (!tokenResult.IsSuccess)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Unable to generate authentication token.",
                        Data = string.Empty,
                        StatusCode = StatusCodes.Status500InternalServerError
                    });
            }

            return Ok(new ApiResponseDto<string>
            {
                Success = true,
                Message = "Login successful.",
                Data = tokenResult.Value,
                StatusCode = StatusCodes.Status200OK
            });
        }
    }
}
