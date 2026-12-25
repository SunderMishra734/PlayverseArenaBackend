using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using PlayverseArena.Application.DTOs;
using PlayverseArena.Application.Interfaces.Services;

namespace PlayverseArena.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserService userService, IValidator<CreateUserDto> createUserValidator, IValidator<UpdateUserDto> updateUserValidator) : ControllerBase
    {
        private readonly IUserService _userService = userService;
        private readonly IValidator<CreateUserDto> _createUserValidator = createUserValidator;
        private readonly IValidator<UpdateUserDto> _updateUserValidator = updateUserValidator;

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            var validationResult = await _createUserValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BuildValidationErrorResponse(validationResult);
            }

            var result = await _userService.CreateUser(dto);
            if (!result.IsSuccess)
            {
                var statusCode = result.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase)
                    ? StatusCodes.Status409Conflict
                    : StatusCodes.Status400BadRequest;

                return StatusCode(statusCode, ApiResponseDto<UserResponseDto>.ErrorResponse(result.Message, statusCode));
            }

            return StatusCode(StatusCodes.Status201Created, new ApiResponseDto<UserResponseDto>
            {
                Success = true,
                Message = result.Message,
                Data = result.Value,
                StatusCode = StatusCodes.Status201Created
            });
        }

        [HttpPut("{userId:int}")]
        public async Task<IActionResult> UpdateUser(int userId, [FromBody] UpdateUserDto dto)
        {
            var validationResult = await _updateUserValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BuildValidationErrorResponse(validationResult);
            }

            var result = await _userService.UpdateUser(userId, dto);
            if (!result.IsSuccess)
            {
                var statusCode = result.Message switch
                {
                    "User not found." => StatusCodes.Status404NotFound,
                    "A user with this email already exists." => StatusCodes.Status409Conflict,
                    _ => StatusCodes.Status400BadRequest
                };

                return StatusCode(statusCode, ApiResponseDto<UserResponseDto>.ErrorResponse(result.Message, statusCode));
            }

            return Ok(ApiResponseDto<UserResponseDto>.SuccessResponse(result.Value, result.Message));
        }

        [HttpDelete("{userId:int}")]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            var result = await _userService.DeleteUser(userId);
            if (!result.IsSuccess)
            {
                var statusCode = result.Message == "User not found."
                    ? StatusCodes.Status404NotFound
                    : StatusCodes.Status400BadRequest;

                return StatusCode(statusCode, ApiResponseDto<bool>.ErrorResponse(result.Message, statusCode));
            }

            return Ok(ApiResponseDto<bool>.SuccessResponse(result.Value, result.Message));
        }

        private BadRequestObjectResult BuildValidationErrorResponse(ValidationResult validationResult)
        {
            var errors = validationResult.Errors.Select(e => new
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
    }
}
