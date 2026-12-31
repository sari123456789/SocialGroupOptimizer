using MyProject.BL.Algorithm.LocalSearch.Moves;
using MyProject.BL.Algorithm.LocalSearch.RuntimeData;
using MyProject.BL.Algorithm.SolutionState;
using MyProject.Core.Domain.ValueObjects;

namespace MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Planning;

/// <summary>
/// שלב איסוף — בונה העברות שמאגדות את כל חברי אשכול מפוצל לקבוצת יעד אחת.
/// </summary>
/// <remarks>
/// <para>לכל חבר שלא בקבוצת היעד — <see cref="MoveCandidate.Transfer"/> מקבוצתו הנוכחית ליעד.</para>
/// <para>חברים שכבר ביעד — מדלגים (אין העברה מיותרת).</para>
/// <para>נקרא מ-<see cref="Strategies.SplitClusterRebalanceStrategy"/> לפני תכנון הפיצוי.</para>
/// </remarks>
public static class ClusterGatheringPlanner
{
    /// <summary>
    /// מחזיר רשימת העברות איסוף — אחת לכל חבר שצריך לעבור לקבוצת היעד.
    /// </summary>
    /// <param name="state">מצב החלוקה הנוכחי.</param>
    /// <param name="profile">פרופיל האשכול המפוצל.</param>
    /// <param name="targetGroupId">קבוצה שאליה נאסף האשכול.</param>
    public static IReadOnlyList<MoveCandidate> BuildGatheringTransfers(
        AssignmentState state,
        ClosedFriendGroupProfile profile,
        GroupId targetGroupId)
    {
        if (state is null)
        {
            throw new ArgumentNullException(nameof(state));
        }

        if (profile is null)
        {
            throw new ArgumentNullException(nameof(profile));
        }

        var transfers = new List<MoveCandidate>();

        foreach (var memberId in profile.Members)
        {
            if (!state.ParticipantToGroup.TryGetValue(memberId, out var currentGroupId))
            {
                continue;
            }

            // כבר בקבוצת היעד — אין צורך בהעברה.
            if (currentGroupId.Equals(targetGroupId))
            {
                continue;
            }

            transfers.Add(MoveCandidate.Transfer(memberId, currentGroupId, targetGroupId));
        }

        return transfers;
    }
}
