using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace NestMate.API.Controllers;

/// <summary>
/// Base controller providing shared functionality for all authenticated API controllers.
/// Eliminates the need to duplicate GetUserId() in every controller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>
    /// Extracts the current user's ID from the JWT claims.
    /// </summary>
    protected int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim!);
    }
}
