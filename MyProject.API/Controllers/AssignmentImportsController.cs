using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.API.Auth;
using MyProject.API.Placement;
using MyProject.API.Placement.Excel;

namespace MyProject.API.Controllers;

[ApiController]
[Authorize]
[Route("api/assignments")]
/// <summary>
/// בקר ליצירת חלוקות מייבוא.
/// כולל הורדת תבנית, יצירה מרשימת משתתפים וייבוא מקובץ.
/// </summary>
public sealed class AssignmentImportsController : ControllerBase
{
    // שירות הייבוא המרכזי שממיר קלט משתמש לחלוקה שמורה.
    private readonly AssignmentSingleSheetImporter _singleSheetImporter;

    /// <summary>
    /// מקבל את שירות הייבוא בלבד.
    /// </summary>
    public AssignmentImportsController(AssignmentSingleSheetImporter singleSheetImporter)
    {
        _singleSheetImporter = singleSheetImporter ?? throw new ArgumentNullException(nameof(singleSheetImporter));
    }

    /// <summary>
    /// מחזיר קובץ תבנית Excel למילוי משתתפים.
    /// </summary>
    [HttpGet("template")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    public IActionResult DownloadTemplate()
    {
        var bytes = ParticipantsExcelTemplateGenerator.CreateTemplateBytes();
        return File(
            bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ParticipantsExcelTemplateGenerator.TemplateFileName);
    }

    /// <summary>
    /// יוצר חלוקה חדשה מתוך רשימת משתתפים שנשלחה כ-JSON.
    /// </summary>
    [HttpPost("create-from-participants")]
    [ProducesResponseType(typeof(AssignmentImportResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AssignmentImportResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AssignmentImportResponseDto>> CreateFromParticipants(
        [FromBody] CreateAssignmentFromParticipantsRequest request,
        CancellationToken cancellationToken)
    {
        var managerId = User.GetManagerId();
        var result = await _singleSheetImporter.CreateFromParticipantsAsync(
            request,
            managerId,
            cancellationToken);

        var response = AssignmentImportResponseDto.FromResult(result);
        if (!result.Success)
        {
            return BadRequest(response);
        }

        return Ok(response);
    }

    /// <summary>
    /// יוצר חלוקה חדשה מתוך קובץ Excel שהועלה בטופס.
    /// </summary>
    [HttpPost("import")]
    [ProducesResponseType(typeof(AssignmentImportResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AssignmentImportResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AssignmentImportResponseDto>> Import(
        IFormFile? file,
        [FromForm] string? assignmentName,
        [FromForm] int? groupCount,
        [FromForm] int? minGroupSize,
        [FromForm] int? maxGroupSize,
        CancellationToken cancellationToken)
    {
        // קובץ חובה, כי ללא תוכן אין מה לייבא.
        if (file is null || file.Length == 0)
        {
            return BadRequest(new AssignmentImportResponseDto
            {
                Errors = new List<string> { "יש לצרף קובץ Excel." },
            });
        }

        // בשלב זה הייבוא תומך רק בקבצי Excel מודרניים.
        if (!string.Equals(Path.GetExtension(file.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new AssignmentImportResponseDto
            {
                Errors = new List<string> { "ניתן להעלות קובץ .xlsx בלבד." },
            });
        }

        var managerId = User.GetManagerId();

        try
        {
            // קוראים את הקובץ לזיכרון כדי להעביר זרם קריא לשירות הייבוא.
            await using var stream = new MemoryStream();
            await file.CopyToAsync(stream, cancellationToken);
            stream.Position = 0;

            var result = await _singleSheetImporter.ImportAsync(
                stream,
                managerId,
                assignmentName ?? "חלוקה חדשה",
                groupCount ?? 2,
                minGroupSize ?? 2,
                maxGroupSize ?? 2,
                cancellationToken);

            var response = AssignmentImportResponseDto.FromResult(result);
            if (!result.Success)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new AssignmentImportResponseDto
            {
                Errors = new List<string> { $"שגיאה בייבוא: {ex.Message}" },
            });
        }
    }
}
