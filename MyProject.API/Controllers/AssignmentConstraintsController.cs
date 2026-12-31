using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.API.Auth;
using MyProject.API.Placement;

namespace MyProject.API.Controllers;

[ApiController]
[Authorize]
[Route("api/assignments/{assignmentId:int}/constraints")]
/// <summary>
/// בקר לניהול אילוצי חלוקה.
/// כולל זוגות חובה, זוגות אסורים ואילוצי סיווג.
/// </summary>
public sealed class AssignmentConstraintsController : ControllerBase
{
    // כל שינוי אילוץ עובר דרך שירות העריכה, כדי לשמור אימות והרשאות במקום אחד.
    private readonly AssignmentEditorService _editor;

    /// <summary>
    /// מקבל את שירות העריכה שמטפל בשינוי האילוצים ובטעינת התוצאה המעודכנת.
    /// </summary>
    public AssignmentConstraintsController(AssignmentEditorService editor)
    {
        _editor = editor ?? throw new ArgumentNullException(nameof(editor));
    }

    /// <summary>
    /// מוסיף אילוץ זוג חובה לחלוקה.
    /// </summary>
    [HttpPost("mandatory-pairs")]
    [ProducesResponseType(typeof(AssignmentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AssignmentEditResult), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AssignmentDetailDto>> AddMandatoryPair(
        int assignmentId,
        [FromBody] AddPairConstraintRequest request,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var result = await _editor.AddMandatoryPairAsync(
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

    /// <summary>
    /// מוחק אילוץ זוג חובה לפי מזהה האילוץ.
    /// </summary>
    [HttpDelete("mandatory-pairs/{constraintId:int}")]
    [ProducesResponseType(typeof(AssignmentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AssignmentEditResult), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AssignmentDetailDto>> DeleteMandatoryPair(
        int assignmentId,
        int constraintId,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var result = await _editor.DeleteMandatoryPairAsync(
            assignmentId,
            managerId,
            constraintId,
            cancellationToken);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result.Detail);
    }

    /// <summary>
    /// מוסיף אילוץ זוג אסור לחלוקה.
    /// </summary>
    [HttpPost("forbidden-pairs")]
    [ProducesResponseType(typeof(AssignmentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AssignmentEditResult), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AssignmentDetailDto>> AddForbiddenPair(
        int assignmentId,
        [FromBody] AddPairConstraintRequest request,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var result = await _editor.AddForbiddenPairAsync(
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

    /// <summary>
    /// מוחק אילוץ זוג אסור לפי מזהה האילוץ.
    /// </summary>
    [HttpDelete("forbidden-pairs/{constraintId:int}")]
    [ProducesResponseType(typeof(AssignmentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AssignmentEditResult), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AssignmentDetailDto>> DeleteForbiddenPair(
        int assignmentId,
        int constraintId,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var result = await _editor.DeleteForbiddenPairAsync(
            assignmentId,
            managerId,
            constraintId,
            cancellationToken);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result.Detail);
    }

    /// <summary>
    /// מוסיף אילוץ סיווג, למשל איזון יחסי או הפרדה לפי מימד.
    /// </summary>
    [HttpPost("classification")]
    [ProducesResponseType(typeof(AssignmentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AssignmentEditResult), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AssignmentDetailDto>> AddClassificationConstraint(
        int assignmentId,
        [FromBody] AddClassificationConstraintRequest request,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var result = await _editor.AddClassificationConstraintAsync(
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

    /// <summary>
    /// מוחק אילוץ סיווג לפי קוד המימד.
    /// </summary>
    [HttpDelete("classification/{dimensionCode}")]
    [ProducesResponseType(typeof(AssignmentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AssignmentEditResult), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AssignmentDetailDto>> DeleteClassificationConstraint(
        int assignmentId,
        string dimensionCode,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var result = await _editor.DeleteClassificationConstraintAsync(
            assignmentId,
            managerId,
            dimensionCode,
            cancellationToken);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result.Detail);
    }
}
