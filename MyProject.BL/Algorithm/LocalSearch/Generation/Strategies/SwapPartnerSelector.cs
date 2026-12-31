using MyProject.Core.Domain.ValueObjects;
using MyProject.BL.Algorithm.LocalSearch.RuntimeData;

namespace MyProject.BL.Algorithm.LocalSearch.Generation.Strategies;

/// <summary>
/// עזר לבחירת בן-זוג להחלפה בקבוצה — החבר עם התרומה הנמוכה ביותר.
/// </summary>
internal static class SwapPartnerSelector
{
    /// <summary>
    /// אם אני רוצה להכניס מישהו לקבוצה הזו, את מי הכי פחות כואב להוציא?
    /// </summary>
    /// <param name="groupId">קבוצת היעד</param>
    /// <param name="snapshot">פרופילי קבוצה ומשתתף</param>
    /// <param name="excludedIds">HashSet — Contains ב-O(1); משתתפים שאסור להחליף</param>
    /// <returns>ParticipantId? — nullable; null אם אין חבר מתאים</returns>
    public static ParticipantId? SelectLowestContributionMember(
        GroupId groupId,
        RuntimeDataSnapshot snapshot,
        HashSet<ParticipantId> excludedIds)
    {
            // מציאת הקבוצה
        if (!snapshot.GroupProfiles.TryGetValue(groupId, out var groupProfile))
        {
            return null;
        }
        ParticipantId? bestPartner = null;
        var bestInsideCount = int.MaxValue;

        foreach (var memberId in groupProfile.Participants)
        {
            //אם אסור להחליף את המשתתף
            if (excludedIds.Contains(memberId))
            {
                continue;
            }

            // מציאת מספר המועדפים בפנים של המשתתף
            var insideCount = snapshot.ParticipantProfiles.TryGetValue(memberId, out var memberProfile)
                ? memberProfile.PreferredInsideCount
                : 0;


            //קודם בוחרים את מי שיש לו הכי מעט קשרים ממומשים בקבוצה.
            //אם יש תיקון, בוחרים לפי מזהה קטן יותר כדי לשמור על עקביות.
            var isBetter = insideCount < bestInsideCount
                || (insideCount == bestInsideCount
                    && bestPartner is not null
                    && string.CompareOrdinal(memberId.Value, bestPartner.Value.Value) < 0);

            if (isBetter)
            {
                bestInsideCount = insideCount;
                bestPartner = memberId;
            }
        }

        return bestPartner;
    }
}
