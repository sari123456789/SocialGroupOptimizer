using MyProject.BL.Algorithm.LocalSearch.Moves;

namespace MyProject.BL.Algorithm.LocalSearch.Generation;

/// <summary>
/// מנקה כפילויות בין הצעות move מאסטרטגיות שונות.
/// </summary>
public static class CandidateDeduplicator
{
    /// <summary>
    /// מסיר הצעות כפולות לפי מפתח קנוני; שומר את הראשונה לכל מפתח.
    /// </summary>
    public static IReadOnlyList<CandidateProposal> Deduplicate(IReadOnlyList<CandidateProposal> proposals)
    {
        if (proposals is null)
        {
            throw new ArgumentNullException(nameof(proposals));
        }

        // HashSet שמכיל מפתחות ייחודיים
        var seenKeys = new HashSet<string>(StringComparer.Ordinal);
        // רשימה שתכיל את ההצעות הייחודיות
        var result = new List<CandidateProposal>(proposals.Count);

        foreach (var proposal in proposals)
        {
            // בניית מפתח קנוני לכל הצעה
            var key = BuildKey(proposal.Move);

            if (seenKeys.Add(key))
            {
                result.Add(proposal);
            }
        }

        return result;
    }

    /// <summary>
    /// תפקיד הפונקציה: בונה מפתח קנוני לכל סוג מהלך — לזיהוי כפילויות.
    /// קלט עיקרי: MoveCandidate.
    /// פלט עיקרי: מחרוזת מפתח ייחודית.
    /// </summary>
    private static string BuildKey(MoveCandidate move)
    {
        return move.MoveType switch
        {
            MoveType.Transfer => $"T|{move.FirstParticipantId.Value}|{move.SourceGroupId.Value}|{move.TargetGroupId.Value}",

            // Swap — קורא לפונקציה נפרדת כי הלוגיקה מורכבת (מיון שני קצוות).
            MoveType.Swap => BuildSwapKey(move),

            _ => throw new ArgumentOutOfRangeException(nameof(move), move.MoveType, "Unsupported move type."),
        };
    }

    /// <summary>
    /// תפקיד הפונקציה: מפתח Swap קנוני — Swap(A,B) זהה ל-Swap(B,A).
    /// </summary>
    private static string BuildSwapKey(MoveCandidate move)
    {
        var secondId = move.SecondParticipantId
            ?? throw new ArgumentException("Swap candidate must have a second participant.", nameof(move));

        // מקבץ את המשתתף והקבוצה לפי המזהה והקבוצה
        var firstEndpoint = (Participant: move.FirstParticipantId.Value, Group: move.SourceGroupId.Value);
        var secondEndpoint = (Participant: secondId.Value, Group: move.TargetGroupId.Value);

        // מקבץ את המשתתף והקבוצה לפי המזהה והקבוצה; ממיין בסדר אלפביתי
        var (low, high) = string.CompareOrdinal(firstEndpoint.Participant, secondEndpoint.Participant) <= 0
            ? (firstEndpoint, secondEndpoint)
            : (secondEndpoint, firstEndpoint);

        return $"S|{low.Participant}@{low.Group}|{high.Participant}@{high.Group}";
    }
}
