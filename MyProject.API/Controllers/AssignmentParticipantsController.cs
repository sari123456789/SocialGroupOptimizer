using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.API.Auth;
using MyProject.API.Placement;

namespace MyProject.API.Controllers;

[ApiController]
[Authorize]
[Route("api/assignments/{assignmentId:int}/participants")]
/// <summary>
/// בקר לניהול משתתפים בתוך חלוקה קיימת.
/// </summary>
public sealed class AssignmentParticipantsController : ControllerBase
{
    // טוען רשימת משתתפים ונתוני סיווג/העדפות לתצוגת משתתפים.
    private readonly AssignmentParticipantsLoader _participantsLoader;
    // מבצע פעולות עריכה על משתתפי החלוקה.
    private readonly AssignmentEditorService _editor;

    /// <summary>
    /// מקבל שירות טעינה ושירות עריכה בלבד.
    /// </summary>
    public AssignmentParticipantsController(
        AssignmentParticipantsLoader participantsLoader,
        AssignmentEditorService editor)
    {
        _participantsLoader = participantsLoader ?? throw new ArgumentNullException(nameof(participantsLoader));
        _editor = editor ?? throw new ArgumentNullException(nameof(editor));
    }

    /// <summary>
    /// מחזיר את כל המשתתפים של חלוקה אחת.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(AssignmentParticipantsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AssignmentParticipantsDto>> GetParticipants(
        int assignmentId,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var result = await _participantsLoader.GetParticipantsAsync(
            assignmentId,
            managerId,
            cancellationToken);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    /// <summary>
    /// מוסיף משתתף חדש לחלוקה ומחזיר את פרטי החלוקה המעודכנים.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(AssignmentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AssignmentEditResult), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AssignmentDetailDto>> AddParticipant(
        int assignmentId,
        [FromBody] AddParticipantRequest request,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var result = await _editor.AddParticipantAsync(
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
    /// מעדכן משתתף לפי מספר הזהות שלו בתוך החלוקה.
    /// </summary>
    [HttpPut("{identity}")]
    [ProducesResponseType(typeof(AssignmentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AssignmentEditResult), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AssignmentDetailDto>> UpdateParticipant(
        int assignmentId,
        string identity,
        [FromBody] UpdateParticipantRequest request,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var result = await _editor.UpdateParticipantAsync(
            assignmentId,
            managerId,
            identity,
            request,
            cancellationToken);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result.Detail);
    }

    /// <summary>
    /// מוחק משתתף מהחלוקה לפי מספר הזהות שלו.
    /// </summary>
    [HttpDelete("{identity}")]
    [ProducesResponseType(typeof(AssignmentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AssignmentEditResult), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AssignmentDetailDto>> DeleteParticipant(
        int assignmentId,
        string identity,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var result = await _editor.DeleteParticipantAsync(
            assignmentId,
            managerId,
            identity,
            cancellationToken);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result.Detail);
    }
}
