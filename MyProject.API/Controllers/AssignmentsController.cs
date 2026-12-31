using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.API.Auth;
using MyProject.API.Placement;

namespace MyProject.API.Controllers;

[ApiController]
[Authorize]
[Route("api/assignments")]
/// <summary>
/// בקר לחלוקות עצמן.
/// כולל רשימת חלוקות, שליפת פרטי חלוקה ועדכון פרטי חלוקה בסיסיים.
/// </summary>
public sealed class AssignmentsController : ControllerBase
{
    // טוען רשימת חלוקות למנהל המחובר.
    private readonly AssignmentPlacementLoader _loader;
    // טוען תמונת חלוקה מלאה לתצוגה.
    private readonly AssignmentDetailLoader _detailLoader;
    // מבצע עריכה של פרטי החלוקה עצמה.
    private readonly AssignmentEditorService _editor;

    /// <summary>
    /// מקבל רק את השירותים הדרושים לניהול החלוקה עצמה.
    /// </summary>
    public AssignmentsController(
        AssignmentPlacementLoader loader,
        AssignmentDetailLoader detailLoader,
        AssignmentEditorService editor)
    {
        _loader = loader ?? throw new ArgumentNullException(nameof(loader));
        _detailLoader = detailLoader ?? throw new ArgumentNullException(nameof(detailLoader));
        _editor = editor ?? throw new ArgumentNullException(nameof(editor));
    }

    /// <summary>
    /// מחזיר את כל החלוקות השמורות של המנהל המחובר.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AssignmentSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AssignmentSummaryDto>>> List(CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var assignments = await _loader.ListAssignmentsAsync(managerId, cancellationToken);
        return Ok(assignments);
    }

    /// <summary>
    /// מחזיר פרטים מלאים של חלוקה אחת, רק אם היא שייכת למנהל המחובר.
    /// </summary>
    [HttpGet("{assignmentId:int}")]
    [ProducesResponseType(typeof(AssignmentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AssignmentDetailDto>> GetDetail(
        int assignmentId,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var result = await _detailLoader.GetDetailAsync(assignmentId, managerId, cancellationToken);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    /// <summary>
    /// מעדכן פרטי חלוקה בסיסיים, למשל שם והגדרות כלליות.
    /// </summary>
    [HttpPut("{assignmentId:int}")]
    [ProducesResponseType(typeof(AssignmentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AssignmentEditResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AssignmentDetailDto>> Update(
        int assignmentId,
        [FromBody] UpdateAssignmentRequest request,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var result = await _editor.UpdateAssignmentAsync(
            assignmentId,
            managerId,
            request,
            cancellationToken);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result.Detail);
    }
}
