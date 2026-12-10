
namespace SdetPortfolio.AiQa.Evaluation;

public sealed record EvaluationSummary
{
    public EvaluationSummary(
        IReadOnlyCollection<FaithfulnessEvaluationReport> evaluations)
    {
        ArgumentNullException.ThrowIfNull(evaluations);

        Total = evaluations.Count;

        Passed = evaluations.Count(
            x => x.Decision == FaithfulnessDecision.Pass);

        Failed = evaluations.Count(
            x => x.Decision == FaithfulnessDecision.Fail);

        NeedsReview = evaluations.Count(
            x => x.Decision == FaithfulnessDecision.Review);

        PassRate = Total == 0
            ? 0
            : (double)Passed / Total * 100;
    }

    public int Total { get; }

    public int Passed { get; }

    public int Failed { get; }

    public int NeedsReview { get; }

    public double PassRate { get; }
}
