// OrderSystem.API/Models/ApiResponse.cs
namespace OrderSystem.API.Models;

public class ApiResponse<T>
{
    public bool Status { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static ApiResponse<T> Success(T data, string message = "Request successful.")
        => new() { Status = true, Message = message, Data = data };

    public static ApiResponse<T> Fail(string message, List<string>? errors = null)
        => new() { Status = false, Message = message, Errors = errors };
}

public class ApiResponse : ApiResponse<object>
{
    public static ApiResponse Success(string message = "Request successful.")
        => new() { Status = true, Message = message };

    public static new ApiResponse Fail(string message, List<string>? errors = null)
        => new() { Status = false, Message = message, Errors = errors };
}