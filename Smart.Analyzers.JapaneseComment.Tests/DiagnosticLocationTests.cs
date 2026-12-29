namespace Smart.Analyzers.JapaneseComment;

using Microsoft.CodeAnalysis;

public sealed class DiagnosticLocationTests
{
    [Theory]
    [InlineData("// abc ｱｲｳ def", "ｱｲｳ")]
    [InlineData("// ｱｲ", "ｱｲ")]
    [InlineData("// ｱ ｲ", "ｱ,ｲ")]
    [InlineData("// （Ａ１）", "（,Ａ,１,）")]
    [InlineData("class C { } // ＡＢ", "ＡＢ")]
    [InlineData("/*ｱ*/", "ｱ")]
    [InlineData("/*\n * ok\n * ｱ\n * ｲ\n */", "ｱ,ｲ")]
    [InlineData("/*ｱ\nｲ*/", "ｱ,ｲ")]
    public void ConsecutiveCharactersOfSameRuleAreLocated(string source, string expected) =>
        Assert.Equal(expected.Split(','), GetTexts(source, DocumentationMode.None));

    [Theory]
    [InlineData(DocumentationMode.None)]
    [InlineData(DocumentationMode.Parse)]
    [InlineData(DocumentationMode.Diagnose)]
    public void DocumentationCommentIsLocatedInAnyMode(DocumentationMode mode)
    {
        const string source =
            """
            class C
            {
                /// <summary>
                /// ｱｲ Ａ
                /// </summary>
                /// <param name="value">ｳ</param>
                /** １ */
                void M(int value) { }
            }
            """;

        Assert.Equal(["ｱｲ", "Ａ", "ｳ", "１"], GetTexts(source, mode));
    }

    private static IEnumerable<string> GetTexts(string source, DocumentationMode mode) =>
        AnalyzerTestRunner.Run(source, mode).Select(d => source.Substring(d.Location.SourceSpan.Start, d.Location.SourceSpan.Length));
}
