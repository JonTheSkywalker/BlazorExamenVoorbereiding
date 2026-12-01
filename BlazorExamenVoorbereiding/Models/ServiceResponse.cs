namespace BlazorExamenVoorbereiding.Models
{
    public class ModelServiceResponse<T>(string exception, StatusServiceResponseEnum status, T? model) : ServiceResponse(status,exception)
    {
        public T? Model { get; internal set; } = model;
    }
    public class ServiceResponse(StatusServiceResponseEnum status,string exception)
    {
        public bool IsSuccess => StatusEnum == StatusServiceResponseEnum.Success;
        public StatusServiceResponseEnum StatusEnum { get; internal set; } = status;
        public string Exception { get; set; } = exception;
    }
    public enum StatusServiceResponseEnum
    {
        NotFound,
        Success,
        Failed,
        Exist,

    }
}
