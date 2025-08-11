namespace Bacon_Prueba_Tecnica.DTOs.Renponses
{
    public class ServiceResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static ServiceResult<T> Ok(T data, string? message = null) =>
            new ServiceResult<T>
            {
                Success = true,
                Message = message ?? "Operation completed successfully.",
                Data = data
            };

        public static ServiceResult<T> Error(string message) =>
            new ServiceResult<T>
            {
                Success = false,
                Message = message,
                Data = default
            };
    }
}
