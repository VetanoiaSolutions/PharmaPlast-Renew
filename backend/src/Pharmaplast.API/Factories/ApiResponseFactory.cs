using Microsoft.AspNetCore.Mvc;
using Pharmaplast.Application.Responses;

namespace Pharmaplast.API.Factories
{
    public static class ApiResponseFactory
    {
        /// <summary>
        /// Model-binding / DataAnnotations failures come back in the SAME shape as service failures
        /// (ServiceResult: isSuccess=false + errorMessages) so the frontend handles one error format.
        /// </summary>
        public static IActionResult CustomValidationErrorResponse(ActionContext context)
        {
            var errors = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Invalid value" : e.ErrorMessage)
                .ToList();

            return new BadRequestObjectResult(ServiceResult<object>.Fail(errors));
        }
    }
}
