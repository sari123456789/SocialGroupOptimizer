using MyProject.Core.Domain.Entities;
using MyProject.Core.Domain.Services;
using MyProject.Core.Domain.ValueObjects;
using MyProject.BL.Algorithm.Initialization;
using MyProject.BL.Algorithm.LocalSearch.Engine;
using MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Evaluation;
using MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Models;
using MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Strategies;
using MyProject.BL.Algorithm.LocalSearch.RuntimeData;
using MyProject.BL.Algorithm.LocalSearch.State;
using MyProject.BL.Algorithm.SolutionState;
using MyProject.BL.Logic.Configuration;
using MyProject.BL.Logic.Scoring;


namespace MyProject.BL.Algorithm.Improvement;

/// <summary>
/// תפקיד המחלקה: תזמור שלב שיפור החלוקה אחרי השיבוץ הראשוני.
/// </summary>

public sealed class AssignmentImprovementOrchestrator : IAssignmentImprovementOrchestrator

{
    // מנוע חיפוש מקומי שמבצע שיפורים דרך Swap/Transfer
    private readonly ILocalSearchEngine _localSearchEngine;

    // אסטרטגיית איזון קבוצות שמחפשת שיפורים על ידי העברת משתתפים בין קבוצות
    private readonly SplitClusterRebalanceStrategy _groupRebalanceStrategy;

    // שירות ניקוד שמחשב את הניקוד של חלוקה נתונה
    private readonly IAssignmentScorer _scorer;

    // שירות אימות שמוודא שהחלוקה עומדת בכל האילוצים
    private readonly IAssignmentValidator _validator;

    // הגדרות אלגוריתם שמכילות פרמטרים כמו מספר מקסימום מעברים, הפעלת Local Search וכו'
    private readonly AlgorithmSettings _settings;

    /// <summary>
    /// בנאי
    /// </summary>
    public AssignmentImprovementOrchestrator(
        ILocalSearchEngine localSearchEngine,
        SplitClusterRebalanceStrategy groupRebalanceStrategy,
        IAssignmentScorer scorer,
        IAssignmentValidator validator,
        AlgorithmSettings settings)
    {
       _localSearchEngine = localSearchEngine ?? throw new ArgumentNullException(nameof(localSearchEngine));
        _groupRebalanceStrategy = groupRebalanceStrategy
            ?? throw new ArgumentNullException(nameof(groupRebalanceStrategy));
        _scorer = scorer ?? throw new ArgumentNullException(nameof(scorer));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }
    /// <summary>
    /// תפקיד הפונקציה: משפר חלוקה חוקית 
    /// </summary>
    /// <param name="input">קלט שמכיל משתתפים, אילוצים, משקלי ניקוד וכו</param>
    /// <returns>תוצאת שיפור עם חלוקה סופית.</returns>
    /// <exception cref="ArgumentNullException">נפילה במקרה שהקלט חסר</exception>
    public AssignmentImprovementResult Improve(AssignmentImprovementInput input)
    {
        if (input is null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        var assignment = input.InitialAssignment;// חלוקה חוקית ראשונית מ-Initial Placement
        var initialScore = _scorer.CalculateScore( // חישוב ניקוד ראשוני
            assignment,
            input.Participants,
            input.ScoringWeights);

        if (!_settings.EnableLocalSearch)
        {
            return AssignmentImprovementResult.Skipped(assignment, initialScore); // אם חיפוש מקומי לא מופעל בהגדרות, מחזירים תוצאה שמציינת שהשיפור דולג עליו
        }

        // בנית מצב חלוקה התחלתי לחיפוש מקומי
        var state = AssignmentStateFactory.CreateFromAssignment(assignment);

        state.CurrentScore = initialScore;



        var searchResult = RunLocalSearch(state, input, initialScore); // חיפוש מקומי ראשון

        var currentState = searchResult.FinalState;

        ValidateAssignment(currentState, input); // אימות שהחלוקה אחרי החיפוש המקומי עדיין חוקית

        for (var passIndex = 0; passIndex < _settings.MaxGroupRebalancePasses; passIndex++)
        {
            // snapshot מחדש — פרופילי אשכולות ותרומה חברתית נגזרים מהמצב הנוכחי.
            var snapshot = RuntimeDataBuilder.Build(currentState, input.Participants);
            var rebalanceContext = new GroupRebalanceEvaluationContext(
                input.Participants,
                input.Constraints,
                input.ScoringWeights);

            var outcome = _groupRebalanceStrategy.SearchForBestImprovement(
                currentState,
                snapshot,
                rebalanceContext);

            var bestResult = outcome.BestResult;
            var applied = bestResult is not null && bestResult.IsValid && bestResult.IsImproving;

            if (!applied) 
            {
                // אין הצעת איזון משפרת — מפסיקים את הלולאה.
                break;
            }

            ApplyGroupRebalanceMoves(currentState, bestResult!, input); // החלת המעברים שהוצעו על ידי GroupRebalance

            // אחרי איזון מוצלח — חיפוש מקומי נוסף לניצול השיפור.
            searchResult = RunLocalSearch(currentState, input, currentState.CurrentScore);
            currentState = searchResult.FinalState;
            ValidateAssignment(currentState, input);
        }

        var improvedAssignment = AssignmentStateConverter.ToAssignment(currentState);
        return AssignmentImprovementResult.Improved(
            improvedAssignment,
            searchResult,
            initialScore);
    }
    /// <summary>
    /// תפקיד הפונקציה: מריצה חיפוש מקומי ומחזיר את התוצאה.
    /// </summary>
    /// <param name="state">מצב החלוקה הנוכחי</param>
    /// <param name="input">קלט שמכיל משתתפים, אילוצים, משקלי ניקוד וכו</param>
    /// <param name="scoreBeforeRun">ניקוד המצב לפני הריצה של החיפוש המקומי</param>
    /// <returns></returns>
    private LocalSearchResult RunLocalSearch( 
        AssignmentState state, 
        AssignmentImprovementInput input, 
        Score scoreBeforeRun) 
    {
        var localSearchInput = new LocalSearchInput( // יצירת קלט עבור מנוע החיפוש המקומי
            state, 
            input.Participants, 
            input.Constraints, 
            input.ScoringWeights, 
            scoreBeforeRun); 
        return _localSearchEngine.Improve(localSearchInput); 
    }
    /// <summary>
    /// תפקיד הפונקציה: החלת המעברים שהוצעו על ידי GroupRebalance על מצב החלוקה הנוכחי.
    /// </summary>
    /// <param name="state">מצב החלוקה הנוכחי</param>
    /// <param name="rebalanceResult">תוצאת החיפוש של GroupRebalance שמכילה את המעברים המוצעים</param>
    /// <param name="input">קלט שמכיל משתתפים, אילוצים, משקלי ניקוד וכו</param>
    /// <exception cref="InvalidOperationException">נפילה במקרה שתוצאת GroupRebalance חסרה מועמד</exception>
    private void ApplyGroupRebalanceMoves(
        AssignmentState state,
        GroupRebalanceResult rebalanceResult,
        AssignmentImprovementInput input)
    {
        var candidate = rebalanceResult.Candidate
            ?? throw new InvalidOperationException("GroupRebalance result is missing its candidate.");

        foreach (var move in candidate.TransferMoves)
        {
            AssignmentStateUpdater.ApplyMoveInPlace(state, move);
        }

        ValidateAssignment(state, input);

        if (rebalanceResult.ScoreAfter is not null)
        {
            state.CurrentScore = rebalanceResult.ScoreAfter.Value;
        }
        else
        {
            var assignment = AssignmentStateConverter.ToAssignment(state); // המרה של מצב החלוקה הנוכחי לאובייקט Assignment כדי לחשב את הניקוד מחדש
            state.CurrentScore = _scorer.CalculateScore( // חישוב ניקוד מחדש אחרי החלת המעברים
                assignment,
                input.Participants,
                input.ScoringWeights);
        }
    }
    /// <summary>
    /// תפקיד הפונקציה: בודק אם החלוקה הנוכחית חוקית.
    /// </summary>
    /// <param name="state">מצב החלוקה הנוכחי</param>
    /// <param name="input">קלט שמכיל משתתפים, אילוצים, משקלי ניקוד וכו</param>
    /// <exception cref="InvalidOperationException">נפילה במקרה שהחלוקה אינה חוקית</exception>
    private void ValidateAssignment(AssignmentState state, AssignmentImprovementInput input)
    {
        var assignment = AssignmentStateConverter.ToAssignment(state);
        if (!_validator.IsValid(assignment, input.Constraints, out var errors))
        {
            var message = errors.Count > 0
                ? string.Join("; ", errors)
                : "Assignment failed final constraint validation.";
            throw new InvalidOperationException(message);
        }
    }
}


