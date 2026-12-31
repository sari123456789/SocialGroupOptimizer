using MyProject.Core.Domain.Services;
using MyProject.BL.Algorithm.LocalSearch.Moves;
using MyProject.BL.Algorithm.LocalSearch.State;
using MyProject.BL.Algorithm.SolutionState;
using MyProject.BL.Logic.Scoring;

namespace MyProject.BL.Algorithm.LocalSearch.Evaluation;

/// <summary>
/// מעריך מהלך — clone, אימות, ניקוד; לא מבצע move על המצב הראשי.
/// </summary>
public sealed class MoveEvaluator : IMoveEvaluator
{
     private readonly IAssignmentValidator _validator;
    private readonly IAssignmentScorer _scorer;

    /// <summary>
    /// יוצר מעריך עם תלויות אימות וניקוד.
    /// </summary>
    /// <param name="validator">מנוע אילוצים — בדרך כלל ConstraintEngine.</param>
    /// <param name="scorer">מנוע ניקוד — בדרך כלל ScoringManager.</param>
    public MoveEvaluator(IAssignmentValidator validator, IAssignmentScorer scorer)
    {
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _scorer = scorer ?? throw new ArgumentNullException(nameof(scorer));
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="currentState"></param>
    /// <param name="proposal"></param>
    /// <param name="context"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public MoveEvaluationResult Evaluate(
        AssignmentState currentState,
        CandidateProposal proposal,
        MoveEvaluationContext context)
    {
        if (currentState is null)
        {
            throw new ArgumentNullException(nameof(currentState));
        }

        if (proposal is null)
        {
            throw new ArgumentNullException(nameof(proposal));
        }

        if (context is null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        // ציון לפני המהלך
        var scoreBefore = currentState.CurrentScore;

        // יישום המהלך על העותק
        var resultingState = AssignmentStateUpdater.ApplyToClone(currentState, proposal.Move);

        // המרה ל-Assignment ב-Core
        var resultingAssignment = AssignmentStateConverter.ToAssignment(resultingState);

         if (!_validator.IsValid(resultingAssignment, context.Constraints, out var errors))
        {
            // מחזיר תוצאה לא חוקית עם הודעות שגיאה
            return MoveEvaluationResult.Invalid(proposal, scoreBefore, errors);
        }

        // חישוב ציון אחרי המהלך
        var scoreAfter = _scorer.CalculateScore(
            resultingAssignment,
            context.Participants,
            context.ScoringWeights);

        // בדיקה האם המצב כבר בוקר
        var wasAlreadyVisited = context.VisitedTracker?.HasSeen(resultingState.CurrentHash) ?? false;

        // מחזיר תוצאה חוקית עם ציון, מצב ו-hash
        return MoveEvaluationResult.Valid(
            proposal,
            scoreBefore,
            scoreAfter,
            resultingState,
            resultingAssignment,
            wasAlreadyVisited);
    }
}
