using System.Net;

namespace EnterpriseManagementSystem.API.CustomMiddleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                //move request to next middleware
                await _next(context);
            }catch(Exception ex)
            {
                await HandleException(context, ex);
            }
        }
        public async Task HandleException(HttpContext context,Exception ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = "An unexpected error occurred.",
                Details = ex.Message
            };
            await context.Response.WriteAsJsonAsync(response);

        }
    }
}
