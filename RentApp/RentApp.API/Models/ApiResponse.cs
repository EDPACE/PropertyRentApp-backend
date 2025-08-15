namespace RentApp.API.Models;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string[] Errors { get; set; } = Array.Empty<string>();
}

public class ApiResponse : ApiResponse<object>
{
}
