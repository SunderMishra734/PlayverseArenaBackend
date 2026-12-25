namespace PlayverseArena.Application.DTOs
{
    public class ApiResponseDto<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T Data { get; set; } = default!;
        public int StatusCode { get; set; }

        public static ApiResponseDto<T> SuccessResponse(T data, string message = "Operation completed successfully")
        {
            return new ApiResponseDto<T>
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = 200
            };
        }

        public static ApiResponseDto<T> ErrorResponse(string message, int statusCode = 400)
        {
            return new ApiResponseDto<T>
            {
                Success = false,
                Message = message,
                Data = default!,
                StatusCode = statusCode
            };
        }
    }
}
