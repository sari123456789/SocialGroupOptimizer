using MyProject.BL.Algorithm.LocalSearch.Moves;
using MyProject.Core.Domain.ValueObjects;

namespace MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Models;

/// <summary>
/// הצעת איזון מלאה — חבילת העברות לאיסוף אשכול מפוצל עם פיצוי לשמירת גודל קבוצות.
/// </summary>
/// <remarks>
/// <para><b>רעיון:</b> חברים עם קשרים הדדיים מפוזרים על כמה קבוצות. במקום Swap בודד,
/// מעבירים את כולם לקבוצת יעד אחת, ומפצים קבוצות אחרות כדי שלא יגדל/יקטן גודל בלי שליטה.</para>
/// <para><b>נוצר ב-:</b> <see cref="Strategies.SplitClusterRebalanceStrategy"/>.</para>
/// <para><b>מוערך ב-:</b> <see cref="Evaluation.GroupRebalanceEvaluator"/>.</para>
/// </remarks>
public sealed class GroupRebalanceCandidate
{
    /// <summary>
    /// יוצר מועמד איזון עם כל המטא-דאטה לדירוג, לוגים והערכה.
    /// </summary>
    public GroupRebalanceCandidate(
        int clusterId,
        IReadOnlyList<ParticipantId> anchorClusterMembers,
        GroupId targetGroupId,
        IReadOnlyList<MoveCandidate> transferMoves,
        string reason,
        double priority)
    {
        if (anchorClusterMembers is null)
        {
            throw new ArgumentNullException(nameof(anchorClusterMembers));
        }

        if (transferMoves is null)
        {
            throw new ArgumentNullException(nameof(transferMoves));
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("Reason is required.", nameof(reason));
        }

        ClusterId = clusterId;
        AnchorClusterMembers = anchorClusterMembers;
        TargetGroupId = targetGroupId;
        TransferMoves = transferMoves;
        Reason = reason;
        Priority = priority;
    }

    /// <summary>מזהה האשכול מ-<see cref="RuntimeData.ClosedFriendGroupProfile"/>.</summary>
    public int ClusterId { get; }

    /// <summary>כל חברי האשכול — גם מי שכבר בקבוצת היעד וגם מי שיועבר אליה.</summary>
    public IReadOnlyList<ParticipantId> AnchorClusterMembers { get; }

    /// <summary>קבוצה שאליה נאספים חברי האשכול.</summary>
    public GroupId TargetGroupId { get; }

    /// <summary>כל ההעברות בחבילה — איסוף + פיצוי (רק <see cref="MoveType.Transfer"/>).</summary>
    public IReadOnlyList<MoveCandidate> TransferMoves { get; }

    /// <summary>הסבר טקסטואלי לדיבוג ולוגים.</summary>
    public string Reason { get; }

    /// <summary>עדיפות היוריסטית — בדרך כלל צפיפות האשכול (<c>DensityScore</c>).</summary>
    public double Priority { get; }
}
