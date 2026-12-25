using System.Net;
using chatyRealtime.Domain.Shared;
using Microsoft.AspNetCore.Mvc;

namespace chatyRealtime.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[ProducesResponseType(typeof(ErrorDetails), (int)HttpStatusCode.BadRequest)]
[ProducesResponseType(typeof(ErrorDetails), (int)HttpStatusCode.Unauthorized)]
[ProducesResponseType(typeof(ErrorDetails), (int)HttpStatusCode.NotFound)]
[ProducesResponseType(typeof(ErrorDetails), (int)HttpStatusCode.Conflict)]
[ProducesResponseType(typeof(ErrorDetails), (int)HttpStatusCode.InternalServerError)]
public class ApiController : ControllerBase
{

}
