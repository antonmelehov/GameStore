using System.Security.Claims;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Features.Users.Dto;
using Gamestore.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gamestore.WebApi.Controllers;

[ApiController]
[Route("api/users")]
public sealed class UsersController(
    IUserAuthService auth,
    IUserManagementService users,
    IPageAccessService pageAccess,
    INotificationPreferenceService notificationPreferences) : ControllerBase
{
    private readonly IUserAuthService _auth = auth;
    private readonly IUserManagementService _users = users;
    private readonly INotificationPreferenceService _notificationPreferences = notificationPreferences;

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        ValidateLoginRequest(request);
        var token = await HandleLoginAsync(request, ct);

        return Ok(new LoginResponse { Token = token });
    }

    [HttpGet]
    [Authorize(Policy = DefaultAccessRights.ViewUser)]
    [ProducesResponseType(typeof(List<UserResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<UserResponse>>> GetAll(CancellationToken ct)
        => Ok(await _users.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    [Authorize(Policy = DefaultAccessRights.ViewUser)]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponse>> GetById(Guid id, CancellationToken ct)
        => Ok(await _users.GetByIdAsync(id, ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = DefaultAccessRights.DeleteUser)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _users.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpPost]
    [Authorize(Policy = DefaultAccessRights.CreateUser)]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var created = await _users.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut]
    [Authorize(Policy = DefaultAccessRights.UpdateUser)]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserResponse>> Update([FromBody] UpdateUserRequest request, CancellationToken ct)
        => Ok(await _users.UpdateAsync(request, ct));

    [HttpGet("{id:guid}/roles")]
    [Authorize(Policy = DefaultAccessRights.ViewUser)]
    [ProducesResponseType(typeof(List<RoleResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<RoleResponse>>> GetRoles(Guid id, CancellationToken ct)
        => Ok(await _users.GetRolesAsync(id, ct));

    [HttpGet("notifications")]
    [Authorize]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<string>> GetNotificationMethods()
        => Ok(_notificationPreferences
            .GetSupportedNotificationMethods()
            .Select(x => x.ToApiValue())
            .ToArray());

    [HttpGet("my/notifications")]
    [Authorize]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<string>>> GetMyNotificationMethods(CancellationToken ct)
    {
        var methods = await _notificationPreferences.GetCurrentUserNotificationMethodsAsync(ct);
        return Ok(methods.Select(x => x.ToApiValue()).ToArray());
    }

    [HttpPut("notifications")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateNotificationMethods([FromBody] UpdateUserNotificationsRequest request, CancellationToken ct)
    {
        var methods = request.Notifications
            .Select(NotificationMethodTypeExtensions.ParseApiValue)
            .ToArray();

        await _notificationPreferences.UpdateCurrentUserNotificationMethodsAsync(methods, ct);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("access")]
    [ProducesResponseType(typeof(UserAccessResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserAccessResponse>> Access([FromBody] UserAccessRequest request, CancellationToken ct)
    {
        var userId = TryGetUserId(User);
        var result = await pageAccess.CheckAsync(request, userId, ct);
        return Ok(result);
    }

    private static Guid? TryGetUserId(ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var id) ? id : null;
    }

    private static void ValidateLoginRequest(LoginRequest request)
    {
        if (request.Model is null)
        {
            throw new ArgumentException("Model is required.", nameof(request));
        }
    }

    private async Task<string> HandleLoginAsync(LoginRequest request, CancellationToken ct)
    {
        return await _auth.LoginAsync(
            request.Model.Login,
            request.Model.Password,
            request.Model.InternalAuth,
            ct);
    }
}
