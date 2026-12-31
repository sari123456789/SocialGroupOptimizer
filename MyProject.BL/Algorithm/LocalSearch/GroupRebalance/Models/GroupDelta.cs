using MyProject.Core.Domain.ValueObjects;

namespace MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Models;

/// <summary>
/// שינוי נטו במספר המשתתפים בקבוצה אחרי רצף העברות.
/// </summary>
/// <remarks>
/// <para>ערך חיובי = הקבוצה קיבלה משתתפים נטו.</para>
/// <para>ערך שלילי = הקבוצה איבדה משתתפים נטו (צריכה פיצוי).</para>
/// <para>מחושב ב-<see cref="Planning.GroupDeltaCalculator"/> ומשמש את <see cref="Planning.CompensationPlanner"/>.</para>
/// </remarks>
public sealed class GroupDelta
{
    public GroupDelta(GroupId groupId, int delta)
    {
        GroupId = groupId;
        Delta = delta;
    }

    /// <summary>הקבוצה שהשתנתה.</summary>
    public GroupId GroupId { get; }

    /// <summary>שינוי נטו במספר המשתתפים (+ או −).</summary>
    public int Delta { get; }
}
