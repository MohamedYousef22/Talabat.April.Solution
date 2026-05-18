namespace Talabat.APIs.Errors
{
    public class ApiExceptionResponse:APiResponse
    {
        public string? Details { get; set; }

        public ApiExceptionResponse(int statusCode,string?message=null,string?details=null):base(statusCode)
        {
            Details = details;
        }
    }
}
