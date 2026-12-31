using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.API.Auth;
using MyProject.API.Placement;

namespace MyProject.API.Controllers;

[ApiController]
[Authorize]
[Route("api/assignments/{assignmentId:int}/participants/{participantId}/explanation")]
/// <summary>
/// בקר להסברי שיבוץ למשתתף בתוך חלוקה.
/// ההסבר הוא קריאה בלבד ואינו משנה את החלוקה.
/// </summary>
public sealed class AssignmentExplanationsController : ControllerBase
{
    // שירות שמרכז את בניית ההסבר למשתתף.
    private readonly AssignmentExplanationLoader _explanationLoader;

    /// <summary>
    /// מקבל את שירות ההסברים בלבד.
    /// </summary>
    public AssignmentExplanationsController(AssignmentExplanationLoader explanationLoader)
    {
        _explanationLoader = explanationLoader ?? throw new ArgumentNullException(nameof(explanationLoader));
    }

    /// <summary>
    /// מחזיר הסבר למה משתתף נמצא בקבוצה שבה הוא שובץ.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(AssignmentExplanationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AssignmentExplanationDto>> GetParticipantExplanation(
        int assignmentId,
        string participantId,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();

        try
        {
            // שגיאות קלט מהשירות מוחזרות כ-BadRequest כדי שהלקוח יקבל הודעה ברורה.
            var explanation = await _explanationLoader.GetExplanationAsync(
                assignmentId,
                participantId,
                managerId,
                cancellationToken);

            if (explanation is null)
            {
                return NotFound();
            }

            return Ok(explanation);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new AssignmentImportResponseDto { Errors = new List<string> { ex.Message } });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new AssignmentImportResponseDto { Errors = new List<string> { ex.Message } });
        }
    }
}
