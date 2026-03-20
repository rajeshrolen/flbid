using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Bigbot.Infrastructure.CustomModal;

namespace Bigbot.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        
        protected ActionResult HandleResponse<T>(ResponseModel<T> response)
        {
            if (response.StatusCode == 500)
            {
                return new JsonResult(response)
                {
                    StatusCode = 500,
                    ContentType = "application/json",
                };
            }

            if (!response.IsSuccess() || response.Data == null)
            {
                return new JsonResult(response)
                {
                    StatusCode = 200,
                    ContentType = "application/json",
                };
            }

             return new JsonResult(response);
        }

        protected ActionResult Error<T>(ResponseModel<T> obj)
        {
            return new JsonResult(obj)
            {
                StatusCode = obj.StatusCode,
                ContentType = "application/json",
            };
        }

        protected ActionResult Success<T>(ResponseModel<T> obj)
        {
            if (obj.Data == null)
                return new JsonResult(obj)
                {
                    StatusCode = obj.StatusCode,
                    ContentType = "application/json",
                };

            return new JsonResult(obj);
        }

        protected ActionResult Unauthorized(string message = "User is Unauthorized")
        {
            return new JsonResult(new ResponseModel<string>(401, message))
            {
                StatusCode = 401,
                ContentType = "application/json",
            };
        }

        protected ActionResult Forbidden(string message = "Access Forbidden")
        {
            return new JsonResult(new ResponseModel<string>(403, message))
            {
                StatusCode = 403,
                ContentType = "application/json",
            };
        }

        protected ActionResult BadRequest(string message = "Bad Request")
        {
            return new JsonResult(new ResponseModel<string>(400, message))
            {
                StatusCode = 200,
                ContentType = "application/json",
            };
        }

        protected ActionResult NotFound(string message = "Not Found")
        {
            return new JsonResult(new ResponseModel<string>(404, message))
            {
                StatusCode = 200,
                ContentType = "application/json",
            };
        }
    
}
}
