

namespace InventoryManagement.Application.Common.Models
{
    public sealed record ApiResponse<T>(bool Success, string Message, T? Data);
    //{
    //    public bool Success { get; init; }
    //    public string Message { get; init; } = string.Empty;
    //    public T? Data { get; init; }
    //}

}