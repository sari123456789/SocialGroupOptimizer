using MyProject.Core.Domain.Entities;
using MyProject.Core.Domain.ValueObjects;
using MyProject.BL.Algorithm.SolutionState;

namespace MyProject.BL.Algorithm.LocalSearch.RuntimeData;

/// <summary>
/// תפקיד המחלקה: בניית נתוני עזר לחיפוש המקומי בתחילת כל איטרציה.
/// המחלקה משתתפת בשלב יצירת מועמדים — מונעת סריקה חוזרת של כל הנתונים.
/// </summary>
public static class RuntimeDataBuilder
{
    /// <summary>
    /// תפקיד הפונקציה: בונה RuntimeDataSnapshot — צילום נתונים — מהחלוקה הנוכחית.
    /// קלט עיקרי: AssignmentState — מצב חלוקה, רשימת משתתפים.
    /// פלט עיקרי: אינדקסים, פרופילים ורשימות ממוינות לאסטרטגיות ה-Generation.
    /// </summary>
    public static RuntimeDataSnapshot Build(
        AssignmentState state,
        IReadOnlyList<Participant> participants)
    {
        if (state is null)
        {
            throw new ArgumentNullException(nameof(state));
        }

        if (participants is null)
        {
            throw new ArgumentNullException(nameof(participants));
        }

        // שלב 1: אינדקסי העדפות — בסיס לכל שאר הניתוח.
        var preferenceIndex = ParticipantPreferenceIndex.Create(participants);
        // שלב 2: אינדקסי הדדיות — משולבים בין משתתפים.
        var mutualPreferenceIndex = MutualPreferenceIndex.Create(preferenceIndex, participants);
        // שלב 3: אינדקסי קבוצות חברים — מזהה אשכולות מפוצלים בין קבוצות.
        var friendClusterIndex = FriendClusterIndex.Create(mutualPreferenceIndex, participants);
        // שלב 4: פרופילי משתתפים — מזהה משתתפים בקבוצות.
        var participantProfiles = BuildParticipantProfiles(state, preferenceIndex);
        // שלב 5: מזהי מבודדים — מזהה משתתפים בקבוצות.
        var isolatedParticipantIds = BuildIsolatedParticipantIds(participantProfiles);
        // שלב 6: מזהי near-miss — מזהה משתתפים בקבוצות.
        var nearMissParticipantIds = BuildNearMissParticipantIds(participantProfiles);
        // שלב 7: קבוצות חלשות — מזהה קבוצות חלשות.
        var weakGroupIdsByWeakness = BuildWeakGroupIdsByWeakness(participantProfiles);
        // שלב 8: פרופילי קבוצות — מזהה קבוצות בקבוצות.
        var groupProfiles = BuildGroupProfiles(state);
        //משתתפים בעלי תרומה נמוכה
        var lowContributionParticipantIdsByGroup = BuildLowContributionParticipantIdsByGroup(
            groupProfiles,
            participantProfiles);
        // שלב 9: פרופילי אשכולות חברים — מזהה אשכולות חברים.
        var closedFriendGroupProfiles = BuildClosedFriendGroupProfiles(
            state,
            mutualPreferenceIndex,
            friendClusterIndex);
        // שלב 10: בניית snapshot — צילום נתונים.
        return new RuntimeDataSnapshot(
            preferenceIndex,
            mutualPreferenceIndex,
            friendClusterIndex,
            participantProfiles,
            groupProfiles,
            closedFriendGroupProfiles,
            isolatedParticipantIds,
            nearMissParticipantIds,
            weakGroupIdsByWeakness,
            lowContributionParticipantIdsByGroup);
    }

    /// <summary>
    /// פרופילי משתתפים — מזהה משתתפים בקבוצות.
    /// </summary>
    private static Dictionary<ParticipantId, ParticipantRuntimeProfile> BuildParticipantProfiles(
        AssignmentState state,
        ParticipantPreferenceIndex preferenceIndex)
    {
        var profiles = new Dictionary<ParticipantId, ParticipantRuntimeProfile>();

        foreach (var (participantId, currentGroupId) in state.ParticipantToGroup)
        {
            var preferences = preferenceIndex.GetPreferredByParticipant(participantId);
            var preferredInsideCount = 0;
            var preferredOutsideCount = 0;

            foreach (var preference in preferences)
            {
                if (IsPreferredInSameGroup(state, participantId, currentGroupId, preference.PreferredParticipantId))
                {
                    preferredInsideCount++;
                }
                else
                {
                    preferredOutsideCount++;
                }
            }

            var hasPreferences = preferences.Count > 0;
            var isIsolated = hasPreferences && preferredInsideCount == 0;
            var isNearMiss = preferredInsideCount > 0 && preferredOutsideCount > 0;

            profiles[participantId] = new ParticipantRuntimeProfile(
                participantId,
                currentGroupId,
                preferredInsideCount,
                preferredOutsideCount,
                isIsolated,
                isNearMiss);
        }

        return profiles;
    }

    /// <summary>
    /// מזהי מבודדים — ממוינים לפי פוטנציאל שיפור (מועדפים-בחוץ יורד).
    /// </summary>
    private static IReadOnlyList<ParticipantId> BuildIsolatedParticipantIds(
        IReadOnlyDictionary<ParticipantId, ParticipantRuntimeProfile> participantProfiles)
    {
        return participantProfiles.Values
            .Where(profile => profile.IsIsolated)
            .OrderByDescending(profile => profile.PreferredOutsideCount)
            .ThenBy(profile => profile.ParticipantId.Value, StringComparer.Ordinal)
            .Select(profile => profile.ParticipantId)
            .ToList();
    }

    /// <summary>
    /// מזהי near-miss — אותו סדר מיון כמו מבודדים.
    /// </summary>
    private static IReadOnlyList<ParticipantId> BuildNearMissParticipantIds(
        IReadOnlyDictionary<ParticipantId, ParticipantRuntimeProfile> participantProfiles)
    {
        return participantProfiles.Values
            .Where(profile => profile.IsNearMiss)
            .OrderByDescending(profile => profile.PreferredOutsideCount)
            .ThenBy(profile => profile.ParticipantId.Value, StringComparer.Ordinal)
            .Select(profile => profile.ParticipantId)
            .ToList();
    }

    /// <summary>
    /// קבוצות חלשות:  PreferredOutsideCount של חברי הקבוצה; רק חולשה 
    /// </summary>
    private static IReadOnlyList<GroupId> BuildWeakGroupIdsByWeakness(
        IReadOnlyDictionary<ParticipantId, ParticipantRuntimeProfile> participantProfiles)
    {
        var weaknessByGroup = new Dictionary<GroupId, int>();

        foreach (var profile in participantProfiles.Values)
        {
            weaknessByGroup.TryGetValue(profile.CurrentGroupId, out var current);
            weaknessByGroup[profile.CurrentGroupId] = current + profile.PreferredOutsideCount;
        }

        return weaknessByGroup
            .Where(entry => entry.Value > 0)
            .OrderByDescending(entry => entry.Value)
            .ThenBy(entry => entry.Key.Value)
            .Select(entry => entry.Key)
            .ToList();
    }

    /// <summary>
    /// לכל קבוצה: חברים ממוינים מתרומה נמוכה לגבוהה (מבודדים ראשונים).
    /// </summary>
    private static Dictionary<GroupId, IReadOnlyList<ParticipantId>> BuildLowContributionParticipantIdsByGroup(
        IReadOnlyDictionary<GroupId, GroupRuntimeProfile> groupProfiles,
        IReadOnlyDictionary<ParticipantId, ParticipantRuntimeProfile> participantProfiles)
    {
        var result = new Dictionary<GroupId, IReadOnlyList<ParticipantId>>();

        foreach (var (groupId, groupProfile) in groupProfiles)
        {
            if (groupProfile.Participants.Count == 0)
            {
                continue;
            }

            //מה שבסוף יוצא מהמיון: משתתפים שהם מזהים קטנים יותר בקבוצה ומועדפים בפנים ובחוץ יותר מבודדים 
            var sorted = groupProfile.Participants // משתתפים בקבוצה
                .Select(memberId => participantProfiles.TryGetValue(memberId, out var profile) ? profile : null)
                .Where(profile => profile is not null) 
                .OrderByDescending(profile => profile!.IsIsolated)// משתתפים שהם מבודדים
                .ThenBy(profile => profile!.PreferredInsideCount) // כמה מועדפים יש לו בפנים?
                .ThenByDescending(profile => profile!.PreferredOutsideCount) // כמה משתתפים נמצאים מחוץ לקבוצה? (בסדר יורד)   
                .ThenBy(profile => profile!.ParticipantId.Value, StringComparer.Ordinal) // משתתפים שהם מזהים קטנים יותר
                .Select(profile => profile!.ParticipantId) 
                .ToList();

            result[groupId] = sorted; // משתתפים שהם מזהים קטנים יותר בקבוצה
        }

        return result;
    }
    /// <summary>
    /// פרופילי קבוצות — מזהה קבוצות בקבוצות.
    /// </summary>
    private static Dictionary<GroupId, GroupRuntimeProfile> BuildGroupProfiles(AssignmentState state)
    {
        var profiles = new Dictionary<GroupId, GroupRuntimeProfile>();

        foreach (var (groupId, participants) in state.GroupToParticipants)
        {
            // משתתפים בקבוצה מועתקים לרשימה
            var participantsCopy = participants.ToList();
            profiles[groupId] = new GroupRuntimeProfile(
                groupId, // מזהה הקבוצה
                participantsCopy, // משתתפים בקבוצה מועתקים לרשימה
                participantsCopy.Count); // גודל הקבוצה
        }

            return profiles; // פרופילי קבוצות בקבוצות
    }

    /// <summary>
    /// תפקיד הפונקציה: בונה פרופילים לקלאסטרים חברים — מזהה אשכולות מפוצלים בין קבוצות.
    /// קלט עיקרי: מצב חלוקה, אינדקס הדדיות, אינדקס קלאסטרים.
    /// פלט עיקרי: רשימת ClosedFriendGroupProfile לכל אשכול עם יותר ממשתתף אחד.
    /// </summary>
    private static List<ClosedFriendGroupProfile> BuildClosedFriendGroupProfiles(
        AssignmentState state,
        MutualPreferenceIndex mutualPreferenceIndex,
        FriendClusterIndex friendClusterIndex)
    {
        var profiles = new List<ClosedFriendGroupProfile>();

        foreach (var cluster in friendClusterIndex.GetClusters())
        {
            if (cluster.Count < 2)
            {
                continue;
            }

            var clusterId = friendClusterIndex.GetClusterId(cluster[0]);
            var mutualConnectionCount = CountMutualConnections(cluster, mutualPreferenceIndex);
            var densityScore = ComputeDensityScore(cluster.Count, mutualConnectionCount);
            var currentGroupIds = cluster
                .Select(memberId => state.ParticipantToGroup[memberId])
                .Distinct()
                .OrderBy(groupId => groupId.Value)
                .ToList();

            profiles.Add(new ClosedFriendGroupProfile(
                clusterId,
                cluster,
                mutualConnectionCount,
                densityScore,
                currentGroupIds,
                isSplitAcrossGroups: currentGroupIds.Count > 1));
        }

        return profiles
            .OrderBy(profile => profile.ClusterId)
            .ToList();
    }
    /// <summary>
    /// הפונקציה סופרת כמה קשרים הדדיים יש בין חברי קבוצה.
    /// </summary>
    /// <param name="members">רשימת מזהי המשתתפים בקבוצה.</param>
    /// <param name="mutualPreferenceIndex">אינדקס קשרים הדדיים.</param>
    /// <returns></returns>
    private static int CountMutualConnections(
        IReadOnlyList<ParticipantId> members,
        MutualPreferenceIndex mutualPreferenceIndex)
    {
        var connectionCount = 0;

        for (var i = 0; i < members.Count; i++)
        {
            for (var j = i + 1; j < members.Count; j++)
            {
                if (mutualPreferenceIndex.AreMutual(members[i], members[j]))
                {
                    connectionCount++;
                }
            }
        }

        return connectionCount;
    }

    /// <summary>
    /// הפונקציה מחשבת צפיפות קשרים בתוך קבוצה.
    /// מתוך כל הקשרים האפשריים בקבוצה — איזה אחוז באמת קיים?
    /// </summary>
    /// <param name="memberCount"></param>
    /// <param name="mutualConnectionCount"></param>
    /// <returns></returns>
    private static double ComputeDensityScore(int memberCount, int mutualConnectionCount)
    {
        if (memberCount < 2)
        {
            return 0;
        }

        var maxPossibleConnections = memberCount * (memberCount - 1) / 2.0;
        return mutualConnectionCount / maxPossibleConnections;
    }

    private static bool IsPreferredInSameGroup(
        AssignmentState state,
        ParticipantId participantId,
        GroupId currentGroupId,
        ParticipantId preferredParticipantId)
    {
        return state.ParticipantToGroup.TryGetValue(preferredParticipantId, out var preferredGroupId)
            && preferredGroupId == currentGroupId;
    }
}
