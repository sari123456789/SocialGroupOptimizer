using MyProject.Core.Domain.Entities;
using MyProject.Core.Domain.ValueObjects;

namespace MyProject.BL.Algorithm.LocalSearch.RuntimeData;

/// <summary>
/// אינדקס מהיר להעדפות משתתפים — סטטי, לא תלוי בחלוקה נוכחית.
/// </summary>
/// <remarks>
/// <para>תפקיד: ארבעה מבני lookup — מי העדיף את מי, HashSet ל-O(1), מי העדיף אותי, דירוג (Rank) לכל זוג.</para>
/// <para>נקרא מ-: <see cref="RuntimeDataBuilder"/>,
/// <see cref="MutualPreferenceIndex.Create"/>.</para>
/// </remarks>
public sealed class ParticipantPreferenceIndex
{
    //מילון לשמירת רשימת העדפות ממוינת לפי Rank לכל משתתף (המשתתף הוא המפתח והערך הוא הרשימה הממוינת)
    private readonly Dictionary<ParticipantId, IReadOnlyList<Preference>> _preferencesByParticipant;
    //מילון לשמירת מזהי משתתפים שהמשתתף העדיף
    private readonly Dictionary<ParticipantId, HashSet<ParticipantId>> _preferredParticipantIdsByParticipant;
    //מילון לשמירת רשימת משתתפים שהעדיפו אותו
    private readonly Dictionary<ParticipantId, List<ParticipantId>> _participantsWhoPrefer;
    //מילון לשמירת דירוג (Rank) של העדפה בין זוג משתתפים (מי העדיף את מי ובאיזה סדר)
    private readonly Dictionary<ParticipantId, Dictionary<ParticipantId, int>> _rankByParticipantPair;

    private ParticipantPreferenceIndex(
        Dictionary<ParticipantId, IReadOnlyList<Preference>> preferencesByParticipant,
        Dictionary<ParticipantId, HashSet<ParticipantId>> preferredParticipantIdsByParticipant,
        Dictionary<ParticipantId, List<ParticipantId>> participantsWhoPrefer,
        Dictionary<ParticipantId, Dictionary<ParticipantId, int>> rankByParticipantPair)
    {
        _preferencesByParticipant = preferencesByParticipant;
        _preferredParticipantIdsByParticipant = preferredParticipantIdsByParticipant;
        _participantsWhoPrefer = participantsWhoPrefer;
        _rankByParticipantPair = rankByParticipantPair;
    }

    /// <summary>
    /// בונה אינדקס העדפות מרשימת משתתפים — ממוין לפי Rank.
    /// </summary>
    /// <param name="participants">כל המשתתפים עם רשימות ההעדפות שלהם.</param>
    /// <returns>אינדקס מוכן לשאילתות O(1).</returns>
    /// <remarks>
    /// <para>נקרא מ-: <see cref="RuntimeDataBuilder.Build"/> (שלב ראשון בבניית snapshot).</para>
    /// </remarks>
    public static ParticipantPreferenceIndex Create(IReadOnlyList<Participant> participants)
    {
        if (participants is null)
        {
            throw new ArgumentNullException(nameof(participants));
        }

        // מילונים לחיפוש O(1) במהלך Local Search (אלפי קריאות).
        var preferencesByParticipant = new Dictionary<ParticipantId, IReadOnlyList<Preference>>();//  רשימת העדפות ממוינת לפי Rank
        var preferredParticipantIdsByParticipant = new Dictionary<ParticipantId, HashSet<ParticipantId>>();//מילון לשמירת מזהי משתתפים שהמשתתף העדיף (לבדיקה מהירה אם משתתף מסוים נמצא ברשימת ההעדפות)
        var participantsWhoPrefer = new Dictionary<ParticipantId, List<ParticipantId>>();// משתתף רשימת משתתפים שהעדיפו אותו (כיוון הפוך)
        var rankByParticipantPair = new Dictionary<ParticipantId, Dictionary<ParticipantId, int>>();//מילון לשמירת דירוג (Rank) של העדפה בין זוג משתתפים (מי העדיף את מי ובאיזה סדר)
        // משתתפים ברשימה מועתקים לרשימה
        foreach (var participant in participants)
        {
            // מתקבלת רשימת העדפות ממוינת לפי Rank לכל משתתף
            var sortedPreferences = participant.Preferences
                .OrderBy(preference => preference.Rank)
                .ToList();
            //מכניסים את הרשימה למילון שהמשתתף הוא המפתח והערך הוא הרשימה הממוינת
            preferencesByParticipant[participant.Id] = sortedPreferences; 

            // משתתפים שהעדיף אותו מועתקים לרשימה
            var preferredIds = sortedPreferences
                .Select(preference => preference.PreferredParticipantId)
                .ToHashSet();

            //מכניסים את הרשימה למילון שהמשתתף הוא המפתח והערך הוא הרשימה של המשתתפים שהמשתתף הנוכחי העדיף
            preferredParticipantIdsByParticipant[participant.Id] = preferredIds;

            //מילון לשמירת דירוגים עבור המשתתף הנוכחי בלולאה והמועדף שלו בסדר של העדפה
            var ranks = new Dictionary<ParticipantId, int>(sortedPreferences.Count);
            foreach (var preference in sortedPreferences)
            {
                //מכניסים את הדירוג למילון שהמשתתף הוא המפתח והערך הוא הדירוג (Rank) של העדפה בין זוג משתתפים (מי העדיף את מי ובאיזה סדר)
                ranks[preference.PreferredParticipantId] = preference.Rank;

                //מכניסים את ההעדפה למילון שהמשתתף שהעדיף אותו הוא המפתח והערך הוא הדירוג (Rank) של העדפה בין זוג משתתפים (מי העדיף את מי ובאיזה סדר)
                //אם המשתתף שהעדיף אותו לא קיים במילון, מוציאים רשימה ריקה ומכניסים אותה למילון
                if (!participantsWhoPrefer.TryGetValue(preference.PreferredParticipantId, out var preferrers))
                {
                    preferrers = new List<ParticipantId>();//רשימה ריקה
                    participantsWhoPrefer[preference.PreferredParticipantId] = preferrers; //מכניסים את המשתתף שהעדיף אותו למילון שהמשתתף הוא המפתח והערך הוא הרשימה של המשתתפים שהעדיף אותו
                }
                //מכניסים את המשתתף הנוכחי לרשימה של המשתתפים שהעדיף אותו
                preferrers.Add(participant.Id); 
            }

            rankByParticipantPair[participant.Id] = ranks;
        }

        return new ParticipantPreferenceIndex(
            preferencesByParticipant,
            preferredParticipantIdsByParticipant,
            participantsWhoPrefer,
            rankByParticipantPair);
    }

    /// <summary>
    /// מחזיר את רשימת ההעדפות של משתתף — ממוינת לפי Rank.
    /// </summary>
    /// <param name="participantId">מזהה המשתתף.</param>
    /// <returns>רשימת Preference; ריקה אם אין העדפות.</returns>
    /// <remarks>
    /// <para>נקרא מ-: <see cref="RuntimeDataBuilder"/> (BuildParticipantProfiles),
    /// <see cref="MutualPreferenceIndex.Create"/>.</para>
    /// </remarks>
    public IReadOnlyList<Preference> GetPreferredByParticipant(ParticipantId participantId)
    {
        //מחזיר את הרשימת העדפות ממוינת לפי Rank של המשתתף הנוכחי
        if (_preferencesByParticipant.TryGetValue(participantId, out var preferences))
        {
            return preferences;
        }

        //אם אין העדפות, מחזיר רשימה ריקה
        return Array.Empty<Preference>();
    }

    /// <summary>
    /// מחזיר את רשימת המשתתפים שהעדיפו את participantId (כיוון הפוך - משתתף רשימת משתתפים שהעדיפו אותו).
    /// </summary>
    /// <param name="participantId">מזהה המשתתף המבוקש.</param>
    /// <returns>רשימת מזהי משתתפים; ריקה אם אף אחד לא העדיף.</returns>
    public IReadOnlyList<ParticipantId> GetParticipantsWhoPrefer(ParticipantId participantId)
    {
        if (_participantsWhoPrefer.TryGetValue(participantId, out var preferrers))
        {
            return preferrers;
        }

        return Array.Empty<ParticipantId>();
    }

    /// <summary>
    /// בודק האם participantId העדיף את preferredParticipantId — O(1).
    /// </summary>
    /// <param name="participantId">המשתתף שבודקים את ההעדפה שלו.</param>
    /// <param name="preferredParticipantId">המועדף.</param>
    /// <returns>true אם קיימת העדפה; אחרת false.</returns>
    /// <remarks>
    /// <para>נקרא מ-: <see cref="MutualPreferenceIndex.Create"/> (זיהוי הדדיות).</para>
    /// </remarks>
    public bool IsPreferredBy(ParticipantId participantId, ParticipantId preferredParticipantId)
    {
        return _preferredParticipantIdsByParticipant.TryGetValue(participantId, out var preferredIds)
            && preferredIds.Contains(preferredParticipantId);
    }

    /// <summary>
    /// מחזיר את דירוג ההעדפה (Rank) של preferredParticipantId אצל participantId.
    /// </summary>
    /// <param name="participantId">המשתתף שבודקים את ההעדפות שלו.</param>
    /// <param name="preferredParticipantId">המועדף.</param>
    /// <returns>Rank (1 = ראשון); null אם אין העדפה.</returns>
    /// <remarks>
    /// <para>נקרא מ-: IAssignmentScorer עתידי — לחישוב ציון לפי דירוג — אין שימוש חיצוני כרגע.</para>
    /// </remarks>
    public int? GetPreferenceRank(ParticipantId participantId, ParticipantId preferredParticipantId)
    {
        if (!_rankByParticipantPair.TryGetValue(participantId, out var ranks))
        {
            return null;
        }

        return ranks.TryGetValue(preferredParticipantId, out var rank)
            ? rank
            : null;
    }
}
