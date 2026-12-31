using MyProject.Core.Domain.ValueObjects;

namespace MyProject.BL.Algorithm.LocalSearch.GroupRebalance.Models;

/// <summary>
/// תוצאת הערכה להצעת איזון בודדת — חוקיות, שיפור בציון ומצב מתקבל.
/// </summary>
/// <remarks>
/// <para>נוצר ב-<see cref="Evaluation.GroupRebalanceEvaluator.Evaluate"/>.</para>
/// <para><b>Rejected</b> — ההעברות מפרות אילוץ או לא משפרות ציון.</para>
/// <para><b>Accepted</b> — חלוקה חוקית אחרי החבילה; <see cref="IsImproving"/> לפי השוואת ציונים.</para>
/// </remarks>
public sealed class GroupRebalanceResult
{
    private GroupRebalanceResult(
        bool isValid,
        bool isImproving,
        GroupRebalanceCandidate? candidate,
        Score scoreBefore,
        Score? scoreAfter,
        double scoreDelta,
        IReadOnlyList<string> errors)
    {
        IsValid = isValid;
        IsImproving = isImproving;
        Candidate = candidate;
        ScoreBefore = scoreBefore;
        ScoreAfter = scoreAfter;
        ScoreDelta = scoreDelta;
        Errors = errors ?? Array.Empty<string>();
    }

    /// <summary>true אם כל האילוצים מתקיימים אחרי יישום החבילה.</summary>
    public bool IsValid { get; }

    /// <summary>true אם הציון עלה (רק כש-<see cref="IsValid"/>).</summary>
    public bool IsImproving { get; }

    /// <summary>המועמד שהוערך.</summary>
    public GroupRebalanceCandidate? Candidate { get; }

    /// <summary>ציון לפני יישום החבילה.</summary>
    public Score ScoreBefore { get; }

    /// <summary>ציון אחרי יישום — null אם נדחה.</summary>
    public Score? ScoreAfter { get; }

    /// <summary>הפרש ציון (חיובי = שיפור).</summary>
    public double ScoreDelta { get; }

    /// <summary>הודעות אילוץ — ריק בהצלחה.</summary>
    public IReadOnlyList<string> Errors { get; }

    /// <summary>מצב שנדחה — אילוץ נשבר או חלוקה לא חוקית.</summary>
    public static GroupRebalanceResult Rejected(
        GroupRebalanceCandidate candidate,
        Score scoreBefore,
        IReadOnlyList<string> errors) =>
        new(
            isValid: false,
            isImproving: false,
            candidate,
            scoreBefore,
            scoreAfter: null,
            scoreDelta: 0,
            errors);

    /// <summary>מצב שעבר אימות — <see cref="IsImproving"/> נגזר מהשוואת ציונים.</summary>
    public static GroupRebalanceResult Accepted(
        GroupRebalanceCandidate candidate,
        Score scoreBefore,
        Score scoreAfter) =>
        new(
            isValid: true,
            isImproving: scoreAfter.Value > scoreBefore.Value,
            candidate,
            scoreBefore,
            scoreAfter,
            scoreDelta: scoreAfter.Value - scoreBefore.Value,
            errors: Array.Empty<string>());
}
