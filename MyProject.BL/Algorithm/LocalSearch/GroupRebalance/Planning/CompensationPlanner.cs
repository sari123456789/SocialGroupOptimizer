using MyProject.BL.Algorithm.InitialPlacement; // MandatoryUnitMap
using MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Models;
using MyProject.BL.Algorithm.LocalSearch.Moves;
using MyProject.BL.Algorithm.SolutionState;
using MyProject.Core.Domain.ValueObjects;

namespace MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Planning;

/// <summary>
/// שלב פיצוי — מעביר משתתפים מקבוצת היעד לקבוצות שאיבדו חברים באיסוף האשכול.
/// </summary>
/// <remarks>
/// <para><b>למה צריך פיצוי?</b> איסוף האשכול מגדיל את קבוצת היעד ומקטין קבוצות אחרות.
/// בלי פיצוי — אילוצי גודל קבוצה עלולים להישבר.</para>
/// <para><b>רעיון:</b> לכל קבוצה שאיבדה N משתתפים באיסוף, מוציאים N "תורמים" מקבוצת היעד
/// (שאינם חלק מהאשכול) ומעבירים אותם לקבוצות האלה.</para>
/// <para><b>פלט:</b> עד <see cref="DefaultMaxPackages"/> חבילות פיצוי שונות (סדרי בחירת תורמים)
/// — האסטרטגיה מעריכה כל אחת ובוחרת את הטובה ביותר.</para>
/// </remarks>
public static class CompensationPlanner
{
    private const int DefaultMaxPackages = 4;

    /// <summary>
    /// בונה חבילות פיצוי אפשריות — כל חבילה היא רשימת העברות מקבוצת היעד לקבוצות שאיבדו.
    /// </summary>
    /// <param name="state">מצב החלוקה הנוכחי.</param>
    /// <param name="targetGroupId">קבוצת היעד של איסוף האשכול (תורמת את הפיצוי).</param>
    /// <param name="anchorClusterMembers">חברי האשכול — לא יוצאים כתורמים.</param>
    /// <param name="gatheringDeltas">שינויי גודל מאיסוף — מי איבד כמה.</param>
    /// <param name="lowContributionByGroup">משתתפים עם תרומה נמוכה — מועדפים כתורמים.</param>
    /// <param name="mandatoryUnits">יחידות חובה — לא מפצלים MustLink.</param>
    /// <param name="maxPackages">מקסימום סדרי בחירה שונים לנסות.</param>
    public static IReadOnlyList<IReadOnlyList<MoveCandidate>> BuildCompensationPackages(
        AssignmentState state,
        GroupId targetGroupId,
        IReadOnlyList<ParticipantId> anchorClusterMembers,
        IReadOnlyList<GroupDelta> gatheringDeltas,
        IReadOnlyDictionary<GroupId, IReadOnlyList<ParticipantId>>? lowContributionByGroup,
        MandatoryUnitMap? mandatoryUnits,
        int maxPackages = DefaultMaxPackages)
    {
        if (state is null)
        {
            throw new ArgumentNullException(nameof(state));
        }

        if (anchorClusterMembers is null)
        {
            throw new ArgumentNullException(nameof(anchorClusterMembers));
        }

        if (gatheringDeltas is null)
        {
            throw new ArgumentNullException(nameof(gatheringDeltas));
        }

        var anchorSet = anchorClusterMembers.ToHashSet();
        // קבוצות שאיבדו משתתפים באיסוף — צריכות לקבל בחזרה אותו מספר.
        var recipientNeeds = gatheringDeltas
            .Where(delta => delta.Delta < 0 && !delta.GroupId.Equals(targetGroupId))
            .OrderBy(delta => delta.GroupId.Value)
            .Select(delta => (GroupId: delta.GroupId, Count: -delta.Delta))
            .ToList();

        if (recipientNeeds.Count == 0)
        {
            // אף קבוצה לא איבדה — אין צורך בפיצוי (רק איסוף).
            return Array.Empty<IReadOnlyList<MoveCandidate>>();
        }

        var totalNeeded = recipientNeeds.Sum(need => need.Count);
        // תורמים: חברי קבוצת היעד שאינם באשכול ולא יפצלו יחידת חובה.
        var availableDonors = GetAvailableDonors(state, targetGroupId, anchorSet, mandatoryUnits);

        if (availableDonors.Count < totalNeeded)
        {
            // אין מספיק תורמים — חבילת איסוף+פיצוי בלתי אפשרית.
            return Array.Empty<IReadOnlyList<MoveCandidate>>();
        }

        // מנסים כמה סדרי בחירה של תורמים — מעדיפים תחילה תרומה חברתית נמוכה.
        var donorOrderings = BuildDonorOrderings(availableDonors, targetGroupId, lowContributionByGroup, maxPackages);
        var packages = new List<IReadOnlyList<MoveCandidate>>();

        foreach (var donorOrdering in donorOrderings)
        {
            var package = BuildPackageFromOrdering(donorOrdering, targetGroupId, recipientNeeds);
            if (package.Count == totalNeeded)
            {
                packages.Add(package);
            }
        }

        return packages;
    }

    /// <summary>
    /// מחזיר משתתפים בקבוצת היעד שמותר להוציא כתורמי פיצוי.
    /// </summary>
    private static List<ParticipantId> GetAvailableDonors(
        AssignmentState state,
        GroupId targetGroupId,
        HashSet<ParticipantId> anchorSet,
        MandatoryUnitMap? mandatoryUnits)
    {
        if (!state.GroupToParticipants.TryGetValue(targetGroupId, out var targetMembers))
        {
            return new List<ParticipantId>();
        }

        var donors = new List<ParticipantId>();

        foreach (var participantId in targetMembers)
        {
            if (anchorSet.Contains(participantId))
            {
                continue;
            }

            if (WouldSplitMandatoryUnit(participantId, mandatoryUnits))
            {
                // לא מוציאים משתתף שיפריד יחידת חובה (זוג MustLink וכדומה).
                continue;
            }

            donors.Add(participantId);
        }

        return donors;
    }

    /// <summary>
    /// true אם הוצאת המשתתף תשאיר חברי יחידת חובה מאותו סוג בקבוצות שונות.
    /// </summary>
    private static bool WouldSplitMandatoryUnit(ParticipantId participantId, MandatoryUnitMap? mandatoryUnits)
    {
        if (mandatoryUnits is null)
        {
            return false;
        }

        if (!mandatoryUnits.TryGetUnitId(participantId, out var unitId))
        {
            return false;
        }

        return mandatoryUnits.Units.TryGetValue(unitId, out var members) && members.Count > 1;
    }

    /// <summary>
    /// יוצר עד maxPackages סדרי בחירה שונים של תורמים — לגיוון מועמדים.
    /// </summary>
    private static List<List<ParticipantId>> BuildDonorOrderings(
        IReadOnlyList<ParticipantId> availableDonors,
        GroupId targetGroupId,
        IReadOnlyDictionary<GroupId, IReadOnlyList<ParticipantId>>? lowContributionByGroup,
        int maxPackages)
    {
        var orderings = new List<List<ParticipantId>>();
        var seen = new HashSet<string>(StringComparer.Ordinal);

        void TryAdd(IEnumerable<ParticipantId> ordering)
        {
            var list = ordering.ToList();
            var key = string.Join("|", list.Select(id => id.Value));
            if (seen.Add(key))
            {
                orderings.Add(list);
            }
        }

        TryAdd(OrderByLowContributionFirst(availableDonors, targetGroupId, lowContributionByGroup));
        TryAdd(OrderByLowContributionFirst(availableDonors, targetGroupId, lowContributionByGroup).AsEnumerable().Reverse());
        TryAdd(availableDonors.OrderBy(id => id.Value, StringComparer.Ordinal));
        TryAdd(availableDonors.OrderByDescending(id => id.Value, StringComparer.Ordinal));

        return orderings.Take(maxPackages).ToList();
    }

    /// <summary>
    /// ממיין תורמים — קודם מי שתרומתם החברתית לקבוצה הנמוכה ביותר.
    /// </summary>
    private static IEnumerable<ParticipantId> OrderByLowContributionFirst(
        IReadOnlyList<ParticipantId> availableDonors,
        GroupId targetGroupId,
        IReadOnlyDictionary<GroupId, IReadOnlyList<ParticipantId>>? lowContributionByGroup)
    {
        if (lowContributionByGroup is null
            || !lowContributionByGroup.TryGetValue(targetGroupId, out var rankedLowContribution))
        {
            return availableDonors.OrderBy(id => id.Value, StringComparer.Ordinal);
        }

        var rank = new Dictionary<ParticipantId, int>();
        for (var index = 0; index < rankedLowContribution.Count; index++)
        {
            rank.TryAdd(rankedLowContribution[index], index);
        }

        return availableDonors
            .OrderBy(id => rank.TryGetValue(id, out var position) ? position : int.MaxValue)
            .ThenBy(id => id.Value, StringComparer.Ordinal);
    }

    /// <summary>
    /// מקצה תורמים לפי הסדר — כל קבוצה שאיבדה מקבלת בדיוק את מספר התורמים שחסר לה.
    /// </summary>
    private static List<MoveCandidate> BuildPackageFromOrdering(
        IReadOnlyList<ParticipantId> donorOrdering,
        GroupId targetGroupId,
        IReadOnlyList<(GroupId GroupId, int Count)> recipientNeeds)
    {
        var moves = new List<MoveCandidate>();
        var donorIndex = 0;

        foreach (var (destinationGroupId, count) in recipientNeeds)
        {
            for (var i = 0; i < count; i++)
            {
                if (donorIndex >= donorOrdering.Count)
                {
                    return moves;
                }

                var donorId = donorOrdering[donorIndex++];
                moves.Add(MoveCandidate.Transfer(donorId, targetGroupId, destinationGroupId));
            }
        }

        return moves;
    }
}
