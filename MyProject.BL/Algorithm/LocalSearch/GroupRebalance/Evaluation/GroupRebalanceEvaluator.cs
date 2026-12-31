using MyProject.Core.Domain.Services;
using MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Models;
using MyProject.BL.Algorithm.LocalSearch.Moves;
using MyProject.BL.Algorithm.LocalSearch.State;
using MyProject.BL.Algorithm.SolutionState;
using MyProject.BL.Logic.Scoring;

namespace MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Evaluation;

/// <summary>
/// מעריך הצעת איזון אחת — מיישם חבילת העברות על שיבוט, מאמת ומנקד.
/// </summary>
/// <remarks>
/// <para><b>חשוב:</b> לא מבצע מהלכים על <paramref name="currentState"/> המקורי — רק על clone.</para>
/// <para><b>זרימה:</b> שיבוט → יישום כל ה-Transfer ברצף → אימות → ניקוד → Accepted/Rejected.</para>
/// <para>שונה מחיפוש מקומי: כאן מעריכים <b>חבילה שלמה</b> שלמה, לא מהלך בודד.</para>
/// </remarks>
public sealed class GroupRebalanceEvaluator
{
    private readonly IAssignmentValidator _validator;
    private readonly IAssignmentScorer _scorer;

    public GroupRebalanceEvaluator(IAssignmentValidator validator, IAssignmentScorer scorer)
    {
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _scorer = scorer ?? throw new ArgumentNullException(nameof(scorer));
    }

    /// <summary>
    /// מעריך מועמד איזון בודד — מחזיר תוצאה עם חוקיות, ציון ומצב מתקבל.
    /// </summary>
    public GroupRebalanceResult Evaluate(
        AssignmentState currentState,
        GroupRebalanceCandidate candidate,
        GroupRebalanceEvaluationContext context)
    {
        if (currentState is null)
        {
            throw new ArgumentNullException(nameof(currentState));
        }

        if (candidate is null)
        {
            throw new ArgumentNullException(nameof(candidate));
        }

        if (context is null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        var scoreBefore = currentState.CurrentScore;
        // מיישמים את כל ההעברות על עותק — המצב המקורי נשאר ללא שינוי.
        var resultingState = ApplyAllTransfers(currentState, candidate.TransferMoves);
        var resultingAssignment = AssignmentStateConverter.ToAssignment(resultingState);

        if (!_validator.IsValid(resultingAssignment, context.Constraints, out var errors))
        {
            return GroupRebalanceResult.Rejected(candidate, scoreBefore, errors);
        }

        var scoreAfter = _scorer.CalculateScore(
            resultingAssignment,
            context.Participants,
            context.ScoringWeights);

        return GroupRebalanceResult.Accepted(candidate, scoreBefore, scoreAfter);
    }

    /// <summary>
    /// משכפל מצב ומחיל כל העברה בתור — סדר ההעברות קובע את המצב הביניים.
    /// </summary>
    private static AssignmentState ApplyAllTransfers(
        AssignmentState currentState,
        IReadOnlyList<MoveCandidate> transferMoves)
    {
        var clone = AssignmentStateCloner.Clone(currentState);

        foreach (var move in transferMoves)
        {
            AssignmentStateUpdater.ApplyMoveInPlace(clone, move);
        }

        return clone;
    }
}
