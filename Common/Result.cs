namespace GymAI.Api.Common;

public class Result<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = new();

    public static Result<T> Ok(T data, string? message = null) => new() { Success = true, Data = data, Message = message };
    public static Result<T> Fail(string message, params string[] errors) => new() { Success = false, Message = message, Errors = errors.ToList() };
}
