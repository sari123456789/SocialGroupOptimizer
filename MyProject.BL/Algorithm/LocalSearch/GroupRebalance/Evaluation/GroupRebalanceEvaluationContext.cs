using MyProject.Core.Domain.Constraints;
using MyProject.Core.Domain.Entities;
using MyProject.BL.Logic.Configuration;

namespace MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Evaluation;

/// <summary>
/// קלט משותף להערכת הצעות איזון — נתונים שלא משתנים בין מועמדים באותו מעבר.
/// </summary>
/// <remarks>
/// <para>נבנה ב-<see cref="Improvement.AssignmentImprovementOrchestrator"/> לכל מעפר איזון.</para>
/// <para>מועבר ל-<see cref="GroupRebalanceEvaluator"/> ול-<see cref="Strategies.SplitClusterRebalanceStrategy"/>.</para>
/// </remarks>
public sealed class GroupRebalanceEvaluationContext
{
    public GroupRebalanceEvaluationContext(
        IReadOnlyList<Participant> participants,
        IReadOnlyList<IConstraint> constraints,
        ScoringWeights scoringWeights)
    {
        Participants = participants ?? throw new ArgumentNullException(nameof(participants));
        Constraints = constraints ?? throw new ArgumentNullException(nameof(constraints));
        ScoringWeights = scoringWeights ?? throw new ArgumentNullException(nameof(scoringWeights));
    }

    /// <summary>כל המשתתפים — לחישוב ניקוד אחרי יישום החבילה.</summary>
    public IReadOnlyList<Participant> Participants { get; }

    /// <summary>כל האילוצים — לאימות דרך <see cref="Core.Domain.Services.IAssignmentValidator"/>.</summary>
    public IReadOnlyList<IConstraint> Constraints { get; }

    /// <summary>משקלות ניקוד — העדפות, בידוד, איזון סיווג.</summary>
    public ScoringWeights ScoringWeights { get; }
}
