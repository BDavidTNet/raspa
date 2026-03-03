using ScratchManager.Application.Shared;
using ScratchManager.Domain.Exeptions;
using System.Text.Json;

namespace ScratchManager.API.Middlewares
{
    public class ExceptionMiddleware(RequestDelegate next)
    {
        private readonly RequestDelegate _next = next;

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var response = new Response<object>
            {
                Success = false,
                Result = null
            };

            context.Response.ContentType = "application/json";

            switch (exception)
            {
                case Exception400 ex400:
                    context.Response.StatusCode = 400;
                    response.Message = "Solicitud Incorrecta";
                    response.Detail = [ex400.Message];
                    break;

                case Exception401 ex401:
                    context.Response.StatusCode = 401;
                    context.Response.Cookies.Delete("auth");
                    response.Message = "No Autorizado";
                    response.Detail = [ex401.Message];
                    break;

                default:
                    

                    context.Response.StatusCode = 500;
                    response.Message = "Error Interno del Servidor";
                    response.Detail = ["Se ha producido un error inesperado."];
                    break;
            }

            var json = JsonSerializer.Serialize(response);
            return context.Response.WriteAsync(json);
        }

    }
}
