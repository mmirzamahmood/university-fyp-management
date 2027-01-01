using System.Text;
using FypManagement.Application.Common;
using FypManagement.Domain.Common;
using FypManagement.Domain.Entities;
using FypManagement.Domain.Enums;
using FypManagement.Domain.Services;

namespace FypManagement.UnitTests;

public sealed class BusinessRulesTests
{
    [Fact]
    public void EvaluationMath_ComputesWeightedAverageAccurately()
    {
        IReadOnlyList<CriterionScoreInput> inputs =
        [
            new(Guid.NewGuid(), "Problem Formulation", 20m, 20m, [18m, 16m]), // avg 17 -> 17.00
            new(Guid.NewGuid(), "Architecture", 30m, 30m, [24m, 27m]),        // avg 25.5 -> 25.50
            new(Guid.NewGuid(), "Prototype", 30m, 30m, [21m, 27m]),           // avg 24 -> 24.00
            new(Guid.NewGuid(), "Presentation", 20m, 20m, [15m, 15m])         // avg 15 -> 15.00
        ];

        var (finalScore, breakdown) = EvaluationMath.ComputeWeightedTotal(inputs);

        Assert.Equal(81.50m, finalScore);
        Assert.Equal(4, breakdown.Count);
    }

    [Fact]
    public void EvaluationMath_RejectsWeightsNotSummingTo100()
    {
        var ex = Assert.Throws<DomainException>(() => EvaluationMath.ValidateRubricWeights([40m, 40m]));
        Assert.Equal("rubric_weights_sum_mismatch", ex.ErrorCode);
    }

    [Fact]
    public void EvaluationMath_RejectsScoreOutOfBounds()
    {
        Assert.Throws<DomainException>(() => EvaluationMath.ValidateScore(-0.01m, 20m));
        Assert.Throws<DomainException>(() => EvaluationMath.ValidateScore(20.01m, 20m));
    }

    [Fact]
    public void FileSignatureValidator_AcceptsValidPdfHeader()
    {
        var pdfBytes = Encoding.ASCII.GetBytes("%PDF-1.7\n1 0 obj");
        var (ext, safeName) = FileSignatureValidator.Validate(
            "Proposal Final (v1).pdf",
            "application/pdf",
            pdfBytes.LongLength,
            10_485_760,
            pdfBytes);

        Assert.Equal(".pdf", ext);
        Assert.Equal("Proposal Final _v1_.pdf", safeName);
    }

    [Fact]
    public void FileSignatureValidator_RejectsDisguisedHtmlAsPdf()
    {
        var htmlBytes = Encoding.ASCII.GetBytes("<html><script>alert(1)</script></html>");
        Assert.Throws<ValidationFailedException>(() =>
            FileSignatureValidator.Validate("report.pdf", "application/pdf", htmlBytes.LongLength, 10_485_760, htmlBytes));
    }

    [Fact]
    public void FileSignatureValidator_RejectsActiveSvgAndExeExtensions()
    {
        var svgBytes = Encoding.ASCII.GetBytes("<svg xmlns='http://www.w3.org/2000/svg'></svg>");
        Assert.Throws<ValidationFailedException>(() =>
            FileSignatureValidator.Validate("diagram.svg", "image/svg+xml", svgBytes.LongLength, 10_485_760, svgBytes));

        var exeBytes = new byte[] { 0x4D, 0x5A, 0x90, 0x00 };
        Assert.Throws<ValidationFailedException>(() =>
            FileSignatureValidator.Validate("tool.exe", "application/octet-stream", exeBytes.LongLength, 10_485_760, exeBytes));
    }

    [Fact]
    public void CsvFormulaSanitizer_NeutralizesLeadingFormulaPrefixes()
    {
        Assert.Equal("'=CMD|' /C calc'!A0", CsvFormulaSanitizer.EscapeCell("=CMD|' /C calc'!A0"));
        Assert.Equal("'+SUM(A1:A2)", CsvFormulaSanitizer.EscapeCell("+SUM(A1:A2)"));
        Assert.Equal("'-2+3", CsvFormulaSanitizer.EscapeCell("-2+3"));
        Assert.Equal("'@alert", CsvFormulaSanitizer.EscapeCell("@alert"));
        Assert.Equal("\"Normal, \"\"quoted\"\"\"", CsvFormulaSanitizer.EscapeCell("Normal, \"quoted\""));
    }

    [Fact]
    public void ProjectStatus_ValidatesAllowedAndDisallowedTransitions()
    {
        Assert.True(Project.IsValidTransition(ProjectStatus.Draft, ProjectStatus.ProposalSubmitted));
        Assert.True(Project.IsValidTransition(ProjectStatus.UnderReview, ProjectStatus.RevisionRequired));
        Assert.True(Project.IsValidTransition(ProjectStatus.RevisionRequired, ProjectStatus.ProposalSubmitted));
        Assert.True(Project.IsValidTransition(ProjectStatus.Approved, ProjectStatus.Active));
        Assert.False(Project.IsValidTransition(ProjectStatus.Draft, ProjectStatus.Completed));
        Assert.False(Project.IsValidTransition(ProjectStatus.Approved, ProjectStatus.Draft));
    }

    [Fact]
    public void FypCycle_EnforcesProposalWindowAndGroupSizes()
    {
        var now = DateTimeOffset.UtcNow;
        var cycle = new FypCycle
        {
            Status = FypCycleStatus.Open,
            MinGroupSize = 2,
            MaxGroupSize = 3,
            ProposalOpenUtc = now.AddDays(-1),
            ProposalCloseUtc = now.AddDays(5)
        };

        Assert.True(cycle.IsProposalWindowOpen(now));
        Assert.False(cycle.IsProposalWindowOpen(now.AddDays(10)));

        cycle.MinGroupSize = 4;
        Assert.Throws<DomainException>(() => cycle.ValidateGroupSizeRange());
    }
}
