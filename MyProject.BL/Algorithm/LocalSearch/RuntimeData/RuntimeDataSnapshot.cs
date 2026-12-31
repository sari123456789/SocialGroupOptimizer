using MyProject.Core.Domain.ValueObjects;

namespace MyProject.BL.Algorithm.LocalSearch.RuntimeData;

/// <summary>
/// צילום read-only של נתוני ריצה — נגזר מהחלוקה הנוכחית, לא משנה את מצב השיבוץ.
/// </summary>
/// <remarks>
/// <para><b>תפקיד:</b> אגרגציה של אינדקסים, פרופילים ורשימות מוכנות — כדי שלא יסרקו כל הנתונים מחדש בכל מועמד.</para>
/// <para><b>נבנה ב-:</b> <see cref="RuntimeDataBuilder.Build"/> — בתחילת כל איטרציית חיפוש מקומי, וגם לפני מעפר GroupRebalance.</para>
/// <para><b>נצרך ב-:</b> אסטרטגיות יצירת מועמדים (<c>Generation.Strategies</c>), <c>MoveGenerationPolicy</c>, <c>SplitClusterRebalanceStrategy</c>.</para>
/// <para><b>חשוב:</b> ה-snapshot משקף מצב <i>ברגע הבנייה</i>. אחרי ביצוע מהלך — בונים snapshot חדש.</para>
/// </remarks>
public sealed class RuntimeDataSnapshot
{
    /// <summary>
    /// יוצר snapshot read-only של כל נתוני הריצה לחלוקה נתונה.
    /// </summary>
    public RuntimeDataSnapshot(
        ParticipantPreferenceIndex preferenceIndex,
        MutualPreferenceIndex mutualPreferenceIndex,
        FriendClusterIndex friendClusterIndex,
        IReadOnlyDictionary<ParticipantId, ParticipantRuntimeProfile> participantProfiles,
        IReadOnlyDictionary<GroupId, GroupRuntimeProfile> groupProfiles,
        IReadOnlyList<ClosedFriendGroupProfile> closedFriendGroupProfiles,
        IReadOnlyList<ParticipantId> isolatedParticipantIds,
        IReadOnlyList<ParticipantId> nearMissParticipantIds,
        IReadOnlyList<GroupId> weakGroupIdsByWeakness,
        IReadOnlyDictionary<GroupId, IReadOnlyList<ParticipantId>> lowContributionParticipantIdsByGroup)
    {
        PreferenceIndex = preferenceIndex ?? throw new ArgumentNullException(nameof(preferenceIndex));
        MutualPreferenceIndex = mutualPreferenceIndex ?? throw new ArgumentNullException(nameof(mutualPreferenceIndex));
        FriendClusterIndex = friendClusterIndex ?? throw new ArgumentNullException(nameof(friendClusterIndex));
        ParticipantProfiles = participantProfiles ?? throw new ArgumentNullException(nameof(participantProfiles));
        GroupProfiles = groupProfiles ?? throw new ArgumentNullException(nameof(groupProfiles));
        ClosedFriendGroupProfiles = closedFriendGroupProfiles ?? throw new ArgumentNullException(nameof(closedFriendGroupProfiles));
        IsolatedParticipantIds = isolatedParticipantIds ?? throw new ArgumentNullException(nameof(isolatedParticipantIds));
        NearMissParticipantIds = nearMissParticipantIds ?? throw new ArgumentNullException(nameof(nearMissParticipantIds));
        WeakGroupIdsByWeakness = weakGroupIdsByWeakness ?? throw new ArgumentNullException(nameof(weakGroupIdsByWeakness));
        LowContributionParticipantIdsByGroup = lowContributionParticipantIdsByGroup
            ?? throw new ArgumentNullException(nameof(lowContributionParticipantIdsByGroup));
    }

    /// <summary>
    /// אינדקס העדפות חד-כיווניות — מי העדיף את מי (לפי דירוג).
    /// </summary>
    public ParticipantPreferenceIndex PreferenceIndex { get; }

    /// <summary>
    /// אינדקס קשרים הדדיים — זוגות שהעדיפו אחד את השני.
    /// </summary>
    public MutualPreferenceIndex MutualPreferenceIndex { get; }

    /// <summary>
    /// אינדקס אשכולות חברים — רכיבים קשירים בגרף ההדדי.
    /// </summary>
    public FriendClusterIndex FriendClusterIndex { get; }

    /// <summary>
    /// פרופיל runtime לכל משתתף — קבוצה נוכחית, מועדפים בפנים/בחוץ, דגלי מבודד/near-miss.
    /// </summary>
    public IReadOnlyDictionary<ParticipantId, ParticipantRuntimeProfile> ParticipantProfiles { get; }

    /// <summary>
    /// פרופיל runtime לכל קבוצה — מזהה, רשימת חברים וגודל.
    /// </summary>
    /// <remarks>
    /// מפתח: <see cref="GroupId"/>. משמש לבחירת שותף swap מקבוצת יעד ולחישוב חולשת קבוצה.
    /// </remarks>
    public IReadOnlyDictionary<GroupId, GroupRuntimeProfile> GroupProfiles { get; }

    /// <summary>
    /// פרופיל לכל אשכול חברים הדדי — חברים, צפיפות, האם מפוצל בין קבוצות.
    /// </summary>
    public IReadOnlyList<ClosedFriendGroupProfile> ClosedFriendGroupProfiles { get; }

    /// <summary>
    /// רשימת משתתפים מבודדים — יש להם העדפות, אבל אף מועדף לא בקבוצה שלהם.
    /// </summary>
    public IReadOnlyList<ParticipantId> IsolatedParticipantIds { get; }

    /// <summary>
    /// רשימת משתתפים במצב כמעט-שיפור — חלק מהמועדפים בקבוצה, חלק בחוץ.
    /// </summary>
    public IReadOnlyList<ParticipantId> NearMissParticipantIds { get; }

    /// <summary>
    /// קבוצות חלשות — ממוינות לפי חולשה יורדת.
    /// </summary>
    public IReadOnlyList<GroupId> WeakGroupIdsByWeakness { get; }

    /// <summary>
    /// לכל קבוצה — משתתפים עם תרומה חברתית נמוכה, ממוינים מהנמוך לגבוה.
    /// </summary>
    public IReadOnlyDictionary<GroupId, IReadOnlyList<ParticipantId>> LowContributionParticipantIdsByGroup { get; }
}
