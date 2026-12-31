using MyProject.BL.Algorithm.LocalSearch.Moves;
using MyProject.BL.Algorithm.SolutionState;
using MyProject.BL.Logic.Configuration;

namespace MyProject.BL.Algorithm.LocalSearch.Evaluation;

/// <summary>
/// הערכת אוסף מהלכים — מריץ IMoveEvaluator על כל CandidateProposal.
/// </summary>
public sealed class MoveEvaluationBatch : IMoveEvaluationBatch
{
    private readonly IMoveEvaluator _evaluator;
    private readonly int _maxEvaluations;

    /// <summary>
    /// יוצר batch עם מעריך בודד והגדרות אלגוריתם למגבלה הגנתית.
    /// </summary>
    /// <param name="evaluator">מעריך מהלך בודד — מוזרק מ-DI.</param>
    /// <param name="settings">הגדרות — CandidateCount כמגבלת הערכות.</param>
    public MoveEvaluationBatch(IMoveEvaluator evaluator, AlgorithmSettings settings)
    {
        _evaluator = evaluator ?? throw new ArgumentNullException(nameof(evaluator));

        if (settings is null)
        {
            throw new ArgumentNullException(nameof(settings));
        }
        // מגבלת הערכות - אם CandidateCount חיובי, משתמשים בו, אחרת משתמשים ב-int.MaxValue
        _maxEvaluations = settings.CandidateCount > 0
            ? settings.CandidateCount
            : int.MaxValue;
    }

    /// <inheritdoc />
    public IReadOnlyList<MoveEvaluationResult> EvaluateAll(
        AssignmentState currentState,
        IReadOnlyList<CandidateProposal> proposals, //כל הצעות שנוצרו על ידי המציע
        MoveEvaluationContext context)
    {
        // בדיקות null
        if (currentState is null)
        {
            throw new ArgumentNullException(nameof(currentState));
        }

        if (proposals is null)
        {
            throw new ArgumentNullException(nameof(proposals));
        }

        if (context is null)
        {
            throw new ArgumentNullException(nameof(context));
        }


        if (proposals.Count == 0)
        {
            return Array.Empty<MoveEvaluationResult>();
        }

        var results = new List<MoveEvaluationResult>(Math.Min(proposals.Count, _maxEvaluations));
        var evaluatedCount = 0;

        // עובר על כל הצעות ומעריכה אותן
        foreach (var proposal in proposals)
        {
            if (evaluatedCount >= _maxEvaluations)
            {
                break;
            }

            // מעריך את הצעה בודדת
            results.Add(_evaluator.Evaluate(currentState, proposal, context));
            evaluatedCount++;
        }

        return results; //מחזיר את כל התוצאות שהוערכו
    }
}
