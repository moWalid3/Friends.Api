using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Friends.Api.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class PhotosController : ControllerBase
{
    
}
