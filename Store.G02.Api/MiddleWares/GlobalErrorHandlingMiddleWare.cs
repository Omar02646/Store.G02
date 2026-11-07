using Domain.Exceptions;
using Shared.ErrorsModels;

namespace Store.G02.Api.MiddleWares
{
    public class GlobalErrorHandlingMiddleWare
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalErrorHandlingMiddleWare> _logger;

        public GlobalErrorHandlingMiddleWare(RequestDelegate next,ILogger<GlobalErrorHandlingMiddleWare> logger)
        {
            this._next = next;
            this._logger = logger;
        }


        public async Task InvokeAsync(HttpContext context)
        {


            try
            {

                await _next.Invoke(context);
                if (context.Response.StatusCode == 404)
                {

                    await HandlingNotFoundEndPointAsync(context);
                }
            }
            catch (Exception ex)
            {
                //Log Exception
                _logger.LogError(ex, ex.Message);

                await HandlingErrorsAsync(context, ex);

            }




        }

        private static async Task HandlingErrorsAsync(HttpContext context, Exception ex)
        {
            //1.Set Status Code For Response
            //2.Set Content Type For Response
            //3.Response Object (Body)
            //4.Return Response 


            //context.Response.StatusCode =StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";

            var response = new ErrorDetails()
            {


                ErrorMessage = ex.Message

            };

            response.StatusCode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                BadRequestException=> StatusCodes.Status400BadRequest,
                UnAuthorizedException=> StatusCodes.Status401Unauthorized,
                ValidationException=> HandlingValidationExceptionAsync((ValidationException)ex,response),
                _ => StatusCodes.Status500InternalServerError
            }
            ;

            context.Response.StatusCode = response.StatusCode;


            await context.Response.WriteAsJsonAsync(response);
        }

        private static async Task HandlingNotFoundEndPointAsync(HttpContext context)
        {
            
                context.Response.ContentType = "application/json";

                var response = new ErrorDetails()
                {

                    StatusCode = StatusCodes.Status404NotFound,
                    ErrorMessage = $"End Point {context.Request.Path} is Not Found"

                };
                await context.Response.WriteAsJsonAsync(response);
            
        }


        private static  int HandlingValidationExceptionAsync(ValidationException ex,ErrorDetails response)
        {

            response.Errors = ex.Errors;
            return StatusCodes.Status400BadRequest;

        }

    }
}
