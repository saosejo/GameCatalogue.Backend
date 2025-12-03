using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace Permit.API.ApiUtilities
{
    public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
    {
        private readonly IConfiguration _configuration;

        public ApiExceptionFilterAttribute(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public override void OnException(ExceptionContext context)
        {
            ApiError apiError;

            if (context.Exception is ModelValidationException modelValidationException)
            {
                context.HttpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                apiError = new ApiError(modelValidationException.ModelStateDictionary);
            }
            else
            {
                context.HttpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var showOriginalExceptionMessages = _configuration.GetValue<bool>("Errors:ShowOriginalExceptionMessages");

                var baseExceptionMessage = context.Exception.GetBaseException().Message;
                var msg = showOriginalExceptionMessages ? baseExceptionMessage : "An unexpected error occurred.";

                apiError = new ApiError(msg);
            }

            context.Result = new JsonResult(apiError);
        }
    }
}