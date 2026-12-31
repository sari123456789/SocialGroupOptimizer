namespace MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Models;

/// <summary>
/// תוצאת מעבר חיפוש אחד של איזון קבוצות — המועמד הטוב ביותר וסטטיסטיקות.
/// </summary>
/// <remarks>
/// <para>מוחזר מ-<see cref="Strategies.SplitClusterRebalanceStrategy.SearchForBestImprovement"/>.</para>
/// <para>המתזמר (<see cref="Improvement.AssignmentImprovementOrchestrator"/>) בוחר אם להחיל את <see cref="BestResult"/>.</para>
/// </remarks>
public sealed class GroupRebalanceSearchOutcome
{
    public GroupRebalanceSearchOutcome(GroupRebalanceResult? bestResult)
    {
        BestResult = bestResult;
    }

    /// <summary>ההצעה הטובה ביותר מבין כל המועמדים שהוערכו — null אם אין שיפור חוקי.</summary>
    public GroupRebalanceResult? BestResult { get; }
}
