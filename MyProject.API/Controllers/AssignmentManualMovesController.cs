using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.API.Auth;
using MyProject.API.Placement;

namespace MyProject.API.Controllers;

[ApiController]
[Authorize]
[Route("api/assignments/{assignmentId:int}/manual-move")]
/// <summary>
/// בקר להזזות ידניות של משתתפים בין קבוצות.
/// כולל תצוגה מקדימה לפני שמירה ויישום בפועל עם טיפול בחריגות.
/// </summary>
public sealed class AssignmentManualMovesController : ControllerBase
{
    // שירות שמחשב תוצאה צפויה של הזזה ושומר אותה כאשר מותר.
    private readonly AssignmentManualMoveService _manualMoveService;

    /// <summary>
    /// מקבל את שירות ההזזות הידניות בלבד.
    /// </summary>
    public AssignmentManualMovesController(AssignmentManualMoveService manualMoveService)
    {
        _manualMoveService = manualMoveService ?? throw new ArgumentNullException(nameof(manualMoveService));
    }

    /// <summary>
    /// מחשב תצוגה מקדימה להזזה ידנית בלי לשמור שינוי במסד.
    /// </summary>
    [HttpPost("preview")]
    [ProducesResponseType(typeof(ManualMovePreviewResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ManualMovePreviewResult>> Preview(
        int assignmentId,
        [FromBody] ManualMoveRequestDto request,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var preview = await _manualMoveService.PreviewAsync(
            assignmentId,
            managerId,
            request,
            cancellationToken);

        if (preview is null)
        {
            return NotFound();
        }

        return Ok(preview);
    }

    /// <summary>
    /// מנסה להחיל הזזה ידנית.
    /// מחזיר שגיאה אם ההזזה חסומה או דורשת אישור חריגה.
    /// </summary>
    [HttpPost("apply")]
    [ProducesResponseType(typeof(AssignmentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ManualMovePreviewResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ManualMovePreviewResult), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Apply(
        int assignmentId,
        [FromBody] ManualMoveApplyRequestDto request,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var outcome = await _manualMoveService.ApplyAsync(
            assignmentId,
            managerId,
            request,
            cancellationToken);

        return outcome.Status switch
        {
            ManualMoveApplyOutcome.ResultKind.NotFound => NotFound(),
            ManualMoveApplyOutcome.ResultKind.Blocked => BadRequest(outcome.Preview),
            ManualMoveApplyOutcome.ResultKind.NeedsOverride => Conflict(outcome.Preview),
            ManualMoveApplyOutcome.ResultKind.Applied => Ok(outcome.Detail),
            _ => StatusCode(StatusCodes.Status500InternalServerError),
        };
    }
}
