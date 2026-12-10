
using NUnit.Framework;
using SdetPortfolio.AiQa.Evaluation;

namespace SdetPortfolio.AiQa.Tests.Evaluation;

[TestFixture]
public class EvaluationSummaryTests
{
    [Test]
    public void Constructor_ShouldCountDecisionsCorrectly()
    {
        // Arrange
        var evaluations = new[]
        {
            new FaithfulnessEvaluationReport(
                true, "Faithful", 0.95, FaithfulnessDecision.Pass),

            new FaithfulnessEvaluationReport(
                false, "Not faithful", 0.90, FaithfulnessDecision.Fail),

            new FaithfulnessEvaluationReport(
                true, "Needs review", 0.50, FaithfulnessDecision.Review),

            new FaithfulnessEvaluationReport(
                true, "Faithful", 0.85, FaithfulnessDecision.Pass)
        };

        // Act
        var summary = new EvaluationSummary(evaluations);

        // Assert
        Assert.That(summary.Total, Is.EqualTo(4));
        Assert.That(summary.Passed, Is.EqualTo(2));
        Assert.That(summary.Failed, Is.EqualTo(1));
        Assert.That(summary.NeedsReview, Is.EqualTo(1));
    }

    [Test]
    public void Constructor_ShouldCalculatePassRateCorrectly()
    {
        // Arrange
        var evaluations = new[]
        {
            new FaithfulnessEvaluationReport(
                true, "Faithful", 0.95, FaithfulnessDecision.Pass),

            new FaithfulnessEvaluationReport(
                true, "Faithful", 0.90, FaithfulnessDecision.Pass),

            new FaithfulnessEvaluationReport(
                false, "Not faithful", 0.90, FaithfulnessDecision.Fail),

            new FaithfulnessEvaluationReport(
                true, "Needs review", 0.50, FaithfulnessDecision.Review)
        };

        // Act
        var summary = new EvaluationSummary(evaluations);

        // Assert
        Assert.That(summary.PassRate, Is.EqualTo(50.0));
    }

    [Test]
    public void Constructor_ShouldReturnZeroPassRate_WhenCollectionIsEmpty()
    {
        // Arrange
        var evaluations = Array.Empty<FaithfulnessEvaluationReport>();

        // Act
        var summary = new EvaluationSummary(evaluations);

        // Assert
        Assert.That(summary.Total, Is.Zero);
        Assert.That(summary.PassRate, Is.Zero);
    }

    [Test]
    public void Constructor_ShouldThrow_WhenCollectionIsNull()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => new EvaluationSummary(null!));
    }
}
