using System.Text;
using MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Models;
using MyProject.BL.Algorithm.LocalSearch.Moves;

namespace MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Evaluation;

/// <summary>
/// מונע הערכה כפולה של אותה חבילת העברות.
/// </summary>
/// <remarks>
/// <para>במעבר אחד עלולים להיווצר מועמדים זהים (סדר תורמים שונה אבל אותה תוצאה).</para>
/// <para>החתימה ממוינת לפי מזהה משתתף — יציבה לסדר ההעברות ברשימה.</para>
/// <para>נקרא מ-<see cref="Strategies.SplitClusterRebalanceStrategy"/> לפני כל <see cref="GroupRebalanceEvaluator.Evaluate"/>.</para>
/// </remarks>
public sealed class GroupRebalanceDeduplicator
{
    private readonly HashSet<string> _seenSignatures = new(StringComparer.Ordinal);

    /// <summary>
    /// מנסה לרשום מועמד — מחזיר true רק בפעם הראשונה שרואים את החתימה.
    /// </summary>
    public bool TryRegister(GroupRebalanceCandidate candidate)
    {
        if (candidate is null)
        {
            throw new ArgumentNullException(nameof(candidate));
        }

        var signature = BuildSignature(candidate.TransferMoves);
        return _seenSignatures.Add(signature);
    }

    /// <summary>
    /// בונה מפתח ייחודי: לכל העברה — משתתף:מקור-&gt;יעד, מחובר ב-<c>;</c>.
    /// </summary>
    public static string BuildSignature(IReadOnlyList<MoveCandidate> transferMoves)
    {
        if (transferMoves is null)
        {
            throw new ArgumentNullException(nameof(transferMoves));
        }

        var builder = new StringBuilder();

        // מיון לפי מזהה משתתף — אותה חבילה בסדר שונה תקבל אותה חתימה.
        foreach (var move in transferMoves
                     .OrderBy(m => m.FirstParticipantId.Value, StringComparer.Ordinal))
        {
            if (builder.Length > 0)
            {
                builder.Append(';');
            }

            builder.Append(move.FirstParticipantId.Value)
                .Append(':')
                .Append(move.SourceGroupId.Value)
                .Append("->")
                .Append(move.TargetGroupId.Value);
        }

        return builder.ToString();
    }
}
