
using Microsoft.AspNetCore.Mvc;

namespace StudentManagementAPI.Controllers
{
    public class BaseApiController : ControllerBase
    {
        protected IActionResult SuccessResponse(object data)
        {
            return Ok(new
            {
                Success = true,
                Data = data
            });
        }

        protected IActionResult ErrorResponse(
            int statusCode, string message)
        {
            return StatusCode(statusCode, new
            {
                Success = false,
                Message = message
            });
        }
    }
}
