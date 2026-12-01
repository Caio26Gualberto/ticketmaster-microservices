using Microsoft.AspNetCore.Mvc;
using Ticketmaster.BuildingBlocks.ApiResponse;
using Ticketmaster.BuildingBlocks.Response;

namespace Ticketmaster.BuildingBlocks.Controllers
{
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected ActionResult MapError(Error error)
        {
            var response = new ApiResponse<object>
            {
                IsSuccess = false,
                Code = error.Code,
                Message = error.Message,
            };

            return error.Type switch
            {
                ErrorType.Validation => BadRequest(response),
                ErrorType.NotFound => NotFound(response),
                ErrorType.Unauthorized => Unauthorized(response),
                ErrorType.Forbidden => StatusCode(403, response),
                ErrorType.Conflict => Conflict(response),
                _ => StatusCode(500, response)
            };
        }

        protected ActionResult ToResponse<T>(Result<T> result)
        {
            if (result.IsFailure)
                return MapError(result.Error);

            return Ok(new ApiResponse<T>
            {
                IsSuccess = true,
                Code = result.Code,
                Message = result.Message,
                Data = result.Data
            });
        }

        protected ActionResult ToResponse(Result result)
        {
            if (result.IsFailure)
                return MapError(result.Error);

            return Ok(new ApiResponse<object>
            {
                IsSuccess = true,
                Code = result.Code,
                Message = result.Message,
                Data = null
            });
        }
    }
}
