namespace Smart.Analyzers.JapaneseComment;

public sealed class DescriptorTests
{
    [Fact]
    public void SupportedDiagnosticsAreUniqueAndComplete()
    {
        var analyzer = new JapaneseCommentAnalyzer();
        var descriptors = analyzer.SupportedDiagnostics;

        Assert.Equal(37, descriptors.Length);
        Assert.Equal(descriptors.Length, descriptors.Select(static d => d.Id).Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void RulesUsedInJapaneseSentencesAreDisabledByDefault()
    {
        var disabled = new JapaneseCommentAnalyzer().SupportedDiagnostics
            .Where(static d => !d.IsEnabledByDefault)
            .Select(static d => d.Id);

        Assert.Equal(
            [
                RuleIdentifiers.ExclamationInCommentShouldBeNarrow,
                RuleIdentifiers.AmpersandInCommentShouldBeNarrow,
                RuleIdentifiers.CommaInCommentShouldBeNarrow,
                RuleIdentifiers.DotInCommentShouldBeNarrow,
                RuleIdentifiers.QuestionInCommentShouldBeNarrow,
                RuleIdentifiers.TildeInCommentShouldBeNarrow,
                RuleIdentifiers.MinusInCommentShouldBeNarrow
            ],
            disabled);
    }

    [Fact]
    public void SupportedDiagnosticsReturnsCachedInstance()
    {
        var analyzer = new JapaneseCommentAnalyzer();

        var first = analyzer.SupportedDiagnostics;
        var second = analyzer.SupportedDiagnostics;

        Assert.True(first == second);
    }
}
