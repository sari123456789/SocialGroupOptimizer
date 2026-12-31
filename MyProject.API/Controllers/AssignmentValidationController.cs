using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.API.Auth;
using MyProject.API.Placement;

namespace MyProject.API.Controllers;

[ApiController]
[Authorize]
[Route("api/assignments/{assignmentId:int}/validate")]
/// <summary>
/// בקר להרצת תהליך השיבוץ והאימות על חלוקה שמורה.
/// לאחר ההרצה מחזיר את פרטי החלוקה המעודכנים.
/// </summary>
public sealed class AssignmentValidationController : ControllerBase
{
    // מריץ את תהליך השיבוץ/האימות ושומר את התוצאה.
    private readonly AssignmentInitialPlacementValidator _placementValidator;
    // טוען את החלוקה אחרי הריצה כדי להחזיר ללקוח מצב עדכני.
    private readonly AssignmentDetailLoader _detailLoader;

    /// <summary>
    /// מקבל שירות הרצה ושירות טעינת פרטים.
    /// </summary>
    public AssignmentValidationController(
        AssignmentInitialPlacementValidator placementValidator,
        AssignmentDetailLoader detailLoader)
    {
        _placementValidator = placementValidator ?? throw new ArgumentNullException(nameof(placementValidator));
        _detailLoader = detailLoader ?? throw new ArgumentNullException(nameof(detailLoader));
    }

    /// <summary>
    /// מריץ חלוקה/אימות על החלוקה ומחזיר את התוצאה המעודכנת.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(AssignmentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AssignmentDetailDto>> ValidatePlacement(
        int assignmentId,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        await _placementValidator.ValidateAsync(assignmentId, managerId, cancellationToken);

        // לאחר השמירה נטען מחדש מהמסד כדי להחזיר את המצב העדכני.
        var detail = await _detailLoader.GetDetailAsync(assignmentId, managerId, cancellationToken);
        if (detail is null)
        {
            return NotFound();
        }

        return Ok(detail);
    }
}
