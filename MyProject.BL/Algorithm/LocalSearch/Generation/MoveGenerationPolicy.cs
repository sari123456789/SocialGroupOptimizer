using MyProject.BL.Algorithm.LocalSearch.Moves;
using MyProject.BL.Algorithm.LocalSearch.RuntimeData;
using MyProject.BL.Logic.Configuration;

namespace MyProject.BL.Algorithm.LocalSearch.Generation;

/// <summary>
/// מדיניות יצירת מועמדים — בוחרת אילו אסטרטגיות ירוצו באיטרציה הנוכחית.
/// </summary>
public sealed class MoveGenerationPolicy
{
    // כל האסטרטגיות הרשומות ב-DI — נסרקות לפי Source, לא לפי סדר הרשמה.
    private readonly IReadOnlyList<IMoveCandidateStrategy> _availableStrategies;
    private readonly AlgorithmSettings _settings;

    /// <summary>
    /// יוצר מדיניות עם מאגר אסטרטגיות והגדרות ספים.
    /// </summary>
    public MoveGenerationPolicy(
        IEnumerable<IMoveCandidateStrategy> availableStrategies,
        AlgorithmSettings settings)
    {
        if (availableStrategies is null)
        {
            throw new ArgumentNullException(nameof(availableStrategies));
        }

        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _availableStrategies = availableStrategies.ToList();
    }

    /// <summary>
    /// בוחר את האסטרטגיות הפעילות למצב הנוכחי.
    /// </summary>
    /// <param name="snapshot">פרופילי משתתפים/קבוצות/אשכולות — לבדיקת <c>IsApplicable</c>.</param>
    /// <param name="context">מדדי חיפוש — יחס מבודדים, יחס קבוצות חלשות, סטגנציה.</param>
    /// <returns>רשימת אסטרטגיות שיריצו <c>Generate</c> באיטרציה זו; ריקה רק אם אף אסטרטגיה לא רלוונטית.</returns>
    public IReadOnlyList<IMoveCandidateStrategy> SelectStrategies(
        RuntimeDataSnapshot snapshot,
        MoveGenerationContext context)
    {
        if (snapshot is null)
        {
            throw new ArgumentNullException(nameof(snapshot));
        }

        if (context is null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        // שלב א׳: לפי יחסים וסטגנציה — אילו מקורות (CandidateSource) רצויים עכשיו.
        var desiredSources = BuildDesiredSources(context);

        // שלב ב׳: מצמצמים למימושים שגם רשומים ברשימה הרצויה וגם רלוונטיים לנתוני הריצה.
        var selected = _availableStrategies
            .Where(strategy => desiredSources.Contains(strategy.Source))
            .Where(strategy => strategy.IsApplicable(snapshot, context))
            .ToList();

        if (selected.Count > 0)
        {
            return selected;
        }
        //לא נמצאו אסטרטגיות רלוונטיות, בוחר אסטרטגיה ברירת מחדל עבור מבודדים
        var lowContributionFallback = _availableStrategies
            .Where(strategy => strategy.Source == CandidateSource.LowContribution)
            .Where(strategy => strategy.IsApplicable(snapshot, context))
            .ToList();

        if (lowContributionFallback.Count > 0)
        {
            return lowContributionFallback;
        }

        //לא נמצאו אסטרטגיות רלוונטיות, בוחר אסטרטגיות ברירת מחדל
        return _availableStrategies
            .Where(strategy => strategy.IsApplicable(snapshot, context))
            .ToList();
    }

    /// <summary>
    /// בונה את קבוצת מקורות המועמדים לפי יחסים וסטגנציה.
    /// </summary>
    private HashSet<CandidateSource> BuildDesiredSources(MoveGenerationContext context)
    {
        var sources = new HashSet<CandidateSource>();

        // בעיה חברתית: הרבה מבודדים -> ממקדים בהעברתם לכיוון מועדפים.
        if (context.IsolatedParticipantRatio >= _settings.HighIsolationRatioThreshold)
        {
            sources.Add(CandidateSource.IsolatedParticipant);
        }

        // בעיה ברמת קבוצה: הרבה קבוצות חלשות -> ממקדים בשיפור קבוצות עם העדפות לא ממומשות.
        if (context.WeakGroupRatio >= _settings.HighWeakGroupRatioThreshold)
        {
            sources.Add(CandidateSource.LowScoreGroup);
        }

        // סטגנציה קלה: כמה איטרציות בלי שיפור -> מרחיבים ל"כמעט-שיפור" (חלק מהמועדפים כבר בפנים).
        if (context.IterationsSinceImprovement >= _settings.LightStagnationThreshold)
        {
            sources.Add(CandidateSource.NearMiss);
        }

        // סטגנציה כבדה: עוד יותר איטרציות בלי שיפור -> מוסיפים אקראיות מבוקרת ליציאה ממינימום מקומי.
        if (context.IterationsSinceImprovement >= _settings.HeavyStagnationThreshold)
        {
            sources.Add(CandidateSource.ControlledRandom);
        }

        // מצב רגיל: אין דגלים מיוחדים — LowContribution מספיק לרוב האיטרציות.
        if (sources.Count == 0)
        {
            sources.Add(CandidateSource.LowContribution);
        }

        return sources;
    }
}
