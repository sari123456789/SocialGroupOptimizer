using MyProject.BL.Algorithm.InitialPlacement;
using MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Evaluation;
using MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Models;
using MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Planning;
using MyProject.BL.Algorithm.LocalSearch.Moves;
using MyProject.BL.Algorithm.LocalSearch.RuntimeData;
using MyProject.BL.Algorithm.SolutionState;
using MyProject.Core.Domain.ValueObjects;

namespace MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Strategies;

/// <summary>
/// אסטרטגיית איזון קבוצות — אוספת אשכול חברים מפוצל לקבוצת יעד, עם פיצוי לשמירת גודל.
/// </summary>
/// <remarks>
/// <para><b>מתי רץ:</b> אחרי שחיפוש מקומי נעצר — מתזמר ב-<see cref="Improvement.AssignmentImprovementOrchestrator"/>.</para>
/// <para><b>שונה מ-Local Search:</b> משתמש ב-<see cref="MoveType.Transfer"/> (חבילות), לא ב-Swap בודד.</para>
/// <para><b>זרימה לכל אשכול מפוצל:</b></para>
/// <list type="number">
///   <item><description>דירוג קבוצות יעד — זו עם הכי הרבה חברי אשכול קודם</description></item>
///   <item><description>איסוף — <see cref="ClusterGatheringPlanner"/></description></item>
///   <item><description>חישוב דלתות — <see cref="GroupDeltaCalculator"/></description></item>
///   <item><description>פיצוי — <see cref="CompensationPlanner"/></description></item>
///   <item><description>הערכה — <see cref="GroupRebalanceEvaluator"/>; שומרים את הטוב ביותר</description></item>
/// </list>
/// <para>בכל מעבר מחילים רק את <b>ההצעה הטובה ביותר</b> אחת — לא את כל האשכולות.</para>
/// </remarks>
public sealed class SplitClusterRebalanceStrategy
{
    private readonly GroupRebalanceEvaluator _evaluator;

    public SplitClusterRebalanceStrategy(GroupRebalanceEvaluator evaluator)
    {
        _evaluator = evaluator ?? throw new ArgumentNullException(nameof(evaluator));
    }

    /// <summary>
    /// סורק את כל האשכולות המפוצלים, מעריך מועמדים, ומחזיר את הטוב ביותר + סטטיסטיקות.
    /// </summary>
    public GroupRebalanceSearchOutcome SearchForBestImprovement(
        AssignmentState currentState,
        RuntimeDataSnapshot snapshot,
        GroupRebalanceEvaluationContext context,
        MandatoryUnitMap? mandatoryUnits = null)
    {
        if (currentState is null)
        {
            throw new ArgumentNullException(nameof(currentState));
        }

        if (snapshot is null)
        {
            throw new ArgumentNullException(nameof(snapshot));
        }

        if (context is null)
        {
            throw new ArgumentNullException(nameof(context));
        }
        // יצירת מנוע מונה כפילויות
        var deduplicator = new GroupRebalanceDeduplicator();
        // משתנה שיוצג בסופו של דבר
        GroupRebalanceResult? bestResult = null;

        // עבור כל קבוצה סגורה 
        foreach (var profile in snapshot.ClosedFriendGroupProfiles)
        {
            // מטפלים רק באשכולות שחבריהם מפוזרים על יותר מקבוצה אחת.
            if (!profile.IsSplitAcrossGroups)
            {
                continue;
            }

            // מדרג קבוצות יעד — קודם זו עם הכי הרבה חברי אשכול (שובר שוויון לפי מזהה קבוצה).
            var targetGroups = RankTargetGroups(currentState, profile);

            foreach (var targetGroupId in targetGroups)
            {
                // שלב 1: בנית מועמדי העברות איסוף כלומר מועמדים להעברה מקבוצת המשתתף לקבוצה יעד.
                var gatheringMoves = ClusterGatheringPlanner.BuildGatheringTransfers(
                    currentState,
                    profile,
                    targetGroupId);

                if (gatheringMoves.Count == 0)
                {
                    continue;
                }
                
                var gatheringDeltas = GroupDeltaCalculator.Calculate(gatheringMoves);
                // שלב 2: פיצוי — מוציאים מקבוצת היעד לקבוצות שאיבדו באיסוף.
                var compensationPackages = CompensationPlanner.BuildCompensationPackages(
                    currentState,
                    targetGroupId,
                    profile.Members,
                    gatheringDeltas,
                    snapshot.LowContributionParticipantIdsByGroup,
                    mandatoryUnits);

                foreach (var compensationMoves in compensationPackages)
                {
                    var allMoves = CombineMoves(gatheringMoves, compensationMoves);

                    var candidate = new GroupRebalanceCandidate(
                        profile.ClusterId,
                        profile.Members,
                        targetGroupId,
                        allMoves,
                        reason: $"Gather split cluster {profile.ClusterId} into group {targetGroupId.Value}",
                        priority: profile.DensityScore);

                    if (!deduplicator.TryRegister(candidate))
                    {
                        continue;
                    }

                    var result = _evaluator.Evaluate(currentState, candidate, context);

                    if (!result.IsValid || !result.IsImproving)
                    {
                        continue;
                    }

                    if (bestResult is null || result.ScoreDelta > bestResult.ScoreDelta)
                    {
                        bestResult = result;
                    }
                }
            }
        }

        return new GroupRebalanceSearchOutcome(bestResult);
    }

    /// <summary>
    /// מדרג קבוצות יעד — קודם זו עם הכי הרבה חברי אשכול (שובר שוויון לפי מזהה קבוצה).
    /// </summary>
    private static IReadOnlyList<GroupId> RankTargetGroups(
        AssignmentState state,
        ClosedFriendGroupProfile profile)
    {
        var memberCountByGroup = new Dictionary<GroupId, int>();

        foreach (var memberId in profile.Members)
        {
            if (!state.ParticipantToGroup.TryGetValue(memberId, out var groupId))
            {
                continue;
            }

            memberCountByGroup.TryGetValue(groupId, out var count);
            memberCountByGroup[groupId] = count + 1;
        }

        return memberCountByGroup
            .OrderByDescending(entry => entry.Value)
            .ThenBy(entry => entry.Key.Value)
            .Select(entry => entry.Key)
            .ToList();
    }

    /// <summary>מאחד העברות איסוף והעברות פיצוי לחבילה אחת.</summary>
    private static IReadOnlyList<MoveCandidate> CombineMoves(
        IReadOnlyList<MoveCandidate> gatheringMoves,
        IReadOnlyList<MoveCandidate> compensationMoves)
    {
        var combined = new List<MoveCandidate>(gatheringMoves.Count + compensationMoves.Count);
        combined.AddRange(gatheringMoves);
        combined.AddRange(compensationMoves);
        return combined;
    }

}
