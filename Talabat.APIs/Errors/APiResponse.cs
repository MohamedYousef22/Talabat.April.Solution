
namespace Talabat.APIs.Errors
{
    public class APiResponse
    {

        public int StatusCode { get; set; }
        public string Message { get; set; }

        public APiResponse(int statusCode, string? message = null)
        {
            StatusCode = statusCode;
            Message=message?? GetDefaultMessageForStatusCode(statusCode);


        }

        private string? GetDefaultMessageForStatusCode(int statusCode)
        {
            return statusCode switch
            {
                400 => "Bad Request",
                401 => "Unauthorized",
                404 => "Resource Was Not Found",
                500 => "Errors are The path to The Dark  Side.Errors leads to Anger . Anger leads to hate . Hate leads to career change ",
                _ => null

            };
        }
    }
}
