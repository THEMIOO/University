namespace University.Common
{
    // Esta clase representa el resultado de una operación, incluyendo un mensaje, un indicador de éxito y datos que quisieramos agregar.
    public class OperationResult
    {
        public string Message { get; set; } = string.Empty;
        public bool Success { get; set; }
        public dynamic? Data { get; set; }

        public static OperationResult Ok(string message = "", dynamic? data = null)
            => new OperationResult { Success = true, Message = message, Data = data };

        public static OperationResult Fail(string message, dynamic? data = null)
            => new OperationResult { Success = false, Message = message, Data = data };
    }
}
