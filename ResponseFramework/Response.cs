using System.Net;

namespace WebApiSample.ResponseFramework
{
    public class Response<TResult> : IResponse<TResult>
    {
        public Response(TResult result, bool isSuccessful, string? message, string? errorMessage, HttpStatusCode httpStatusCode)
        {
            Result = result;
            IsSuccessful = isSuccessful;
            Message = message;
            ErrorMessage = errorMessage;
            HttpStatusCode = httpStatusCode;
        }
        public Response(TResult result)
        {
            Result = result;
            if (result != null)
            {
                IsSuccessful = true;
                Message = "Successful";
                ErrorMessage = string.Empty;
                HttpStatusCode = HttpStatusCode.OK;
            }
            else
            {
                IsSuccessful = false;
                Message = string.Empty;
                ErrorMessage = "Error";
                HttpStatusCode = HttpStatusCode.NotFound;
            }

        }
        public Response(string errorMessage , HttpStatusCode httpStatusCode)
        {
            IsSuccessful = false;
            Message = string.Empty;
            ErrorMessage = errorMessage;
            Result = default;
            HttpStatusCode = httpStatusCode;
        }

        public bool IsSuccessful { get; set; }
        public string? Message { get; set; }
        public string? ErrorMessage { get; set; }
        public TResult? Result { get; set; }
        public HttpStatusCode HttpStatusCode { get; set; }
    }
}
