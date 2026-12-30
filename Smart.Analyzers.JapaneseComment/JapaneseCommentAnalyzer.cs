namespace Smart.Analyzers.JapaneseComment;

using System.Collections.Immutable;
using System.Runtime.CompilerServices;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class JapaneseCommentAnalyzer : DiagnosticAnalyzer
{
    private static DiagnosticDescriptor RuleNarrowKana { get; } = new(
        id: RuleIdentifiers.KanaCharacterInCommentShouldBeWide,
        title: "Kana should be wide",
        messageFormat: "Half-width kana (U+FF61-FF9F) is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideAlphabet { get; } = new(
        id: RuleIdentifiers.AlphabetInCommentShouldBeNarrow,
        title: "Alphabet should be narrow",
        messageFormat: "Full-width alphabet (Ａ-Ｚ, ａ-ｚ) is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideNumeric { get; } = new(
        id: RuleIdentifiers.NumericCharacterInCommentShouldBeNarrow,
        title: "Numeric should be narrow",
        messageFormat: "Full-width numeric (０-９) is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideSpace { get; } = new(
        id: RuleIdentifiers.SpaceInCommentShouldBeNarrow,
        title: "Space should be narrow",
        messageFormat: "Full-width space (U+3000) is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideSingleQuotation { get; } = new(
        id: RuleIdentifiers.SingleQuotationInCommentShouldBeNarrow,
        title: "'‘’' should be narrow",
        messageFormat: "Full-width '‘’' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideDoubleQuotation { get; } = new(
        id: RuleIdentifiers.DoubleQuotationInCommentShouldBeNarrow,
        title: "'“”' should be narrow",
        messageFormat: "Full-width '“”' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideMinus { get; } = new(
        id: RuleIdentifiers.MinusInCommentShouldBeNarrow,
        title: "'−' (U+2212) should be narrow",
        messageFormat: "Full-width '−' (U+2212) is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: false);  // Default off

    private static DiagnosticDescriptor RuleWideExclamation { get; } = new(
        id: RuleIdentifiers.ExclamationInCommentShouldBeNarrow,
        title: "'！' should be narrow",
        messageFormat: "Full-width '！' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: false);  // Default off

    private static DiagnosticDescriptor RuleWideQuotationMark { get; } = new(
        id: RuleIdentifiers.QuotationMarkInCommentShouldBeNarrow,
        title: "'＂' should be narrow",
        messageFormat: "Full-width '＂' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideSharp { get; } = new(
        id: RuleIdentifiers.SharpInCommentShouldBeNarrow,
        title: "'＃' should be narrow",
        messageFormat: "Full-width '＃' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideDollar { get; } = new(
        id: RuleIdentifiers.DollarInCommentShouldBeNarrow,
        title: "'＄' should be narrow",
        messageFormat: "Full-width '＄' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWidePercent { get; } = new(
        id: RuleIdentifiers.PercentInCommentShouldBeNarrow,
        title: "'％' should be narrow",
        messageFormat: "Full-width '％' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideAmpersand { get; } = new(
        id: RuleIdentifiers.AmpersandInCommentShouldBeNarrow,
        title: "'＆' should be narrow",
        messageFormat: "Full-width '＆' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: false);  // Default off

    private static DiagnosticDescriptor RuleWideApostrophe { get; } = new(
        id: RuleIdentifiers.ApostropheInCommentShouldBeNarrow,
        title: "'＇' should be narrow",
        messageFormat: "Full-width '＇' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideParenthesis { get; } = new(
        id: RuleIdentifiers.ParenthesisInCommentShouldBeNarrow,
        title: "'（）' should be narrow",
        messageFormat: "Full-width '（）' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideAsterisk { get; } = new(
        id: RuleIdentifiers.AsteriskInCommentShouldBeNarrow,
        title: "'＊' should be narrow",
        messageFormat: "Full-width '＊' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWidePlus { get; } = new(
        id: RuleIdentifiers.PlusInCommentShouldBeNarrow,
        title: "'＋' should be narrow",
        messageFormat: "Full-width '＋' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideComma { get; } = new(
        id: RuleIdentifiers.CommaInCommentShouldBeNarrow,
        title: "'，' should be narrow",
        messageFormat: "Full-width '，' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: false);  // Default off

    private static DiagnosticDescriptor RuleWideHyphen { get; } = new(
        id: RuleIdentifiers.HyphenInCommentShouldBeNarrow,
        title: "'－' should be narrow",
        messageFormat: "Full-width '－' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideDot { get; } = new(
        id: RuleIdentifiers.DotInCommentShouldBeNarrow,
        title: "'．' should be narrow",
        messageFormat: "Full-width '．' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: false);  // Default off

    private static DiagnosticDescriptor RuleWideSlash { get; } = new(
        id: RuleIdentifiers.SlashInCommentShouldBeNarrow,
        title: "'／' should be narrow",
        messageFormat: "Full-width '／' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideColon { get; } = new(
        id: RuleIdentifiers.ColonInCommentShouldBeNarrow,
        title: "'：' should be narrow",
        messageFormat: "Full-width '：' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideSemicolon { get; } = new(
        id: RuleIdentifiers.SemicolonInCommentShouldBeNarrow,
        title: "'；' should be narrow",
        messageFormat: "Full-width '；' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideLessThan { get; } = new(
        id: RuleIdentifiers.LessThanInCommentShouldBeNarrow,
        title: "'＜' should be narrow",
        messageFormat: "Full-width '＜' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideEquals { get; } = new(
        id: RuleIdentifiers.EqualsInCommentShouldBeNarrow,
        title: "'＝' should be narrow",
        messageFormat: "Full-width '＝' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideGreaterThan { get; } = new(
        id: RuleIdentifiers.GreaterThanInCommentShouldBeNarrow,
        title: "'＞' should be narrow",
        messageFormat: "Full-width '＞' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideQuestion { get; } = new(
        id: RuleIdentifiers.QuestionInCommentShouldBeNarrow,
        title: "'？' should be narrow",
        messageFormat: "Full-width '？' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: false);  // Default off

    private static DiagnosticDescriptor RuleWideAtMark { get; } = new(
        id: RuleIdentifiers.AtMarkInCommentShouldBeNarrow,
        title: "'＠' should be narrow",
        messageFormat: "Full-width '＠' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideSquareBracket { get; } = new(
        id: RuleIdentifiers.SquareBracketInCommentShouldBeNarrow,
        title: "'［］' should be narrow",
        messageFormat: "Full-width '［］' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideBackslash { get; } = new(
        id: RuleIdentifiers.BackslashInCommentShouldBeNarrow,
        title: "'＼' should be narrow",
        messageFormat: "Full-width '＼' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideCaret { get; } = new(
        id: RuleIdentifiers.CaretInCommentShouldBeNarrow,
        title: "'＾' should be narrow",
        messageFormat: "Full-width '＾' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideUnderscore { get; } = new(
        id: RuleIdentifiers.UnderscoreInCommentShouldBeNarrow,
        title: "'＿' should be narrow",
        messageFormat: "Full-width '＿' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideBacktick { get; } = new(
        id: RuleIdentifiers.BacktickInCommentShouldBeNarrow,
        title: "'｀' should be narrow",
        messageFormat: "Full-width '｀' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideCurlyBracket { get; } = new(
        id: RuleIdentifiers.CurlyBracketInCommentShouldBeNarrow,
        title: "'｛｝' should be narrow",
        messageFormat: "Full-width '｛｝' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideVerticalBar { get; } = new(
        id: RuleIdentifiers.VerticalBarInCommentShouldBeNarrow,
        title: "'｜' should be narrow",
        messageFormat: "Full-width '｜' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static DiagnosticDescriptor RuleWideTilde { get; } = new(
        id: RuleIdentifiers.TildeInCommentShouldBeNarrow,
        title: "'～〜￣' should be narrow",
        messageFormat: "Full-width '～〜￣' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: false);  // Default off

    private static DiagnosticDescriptor RuleWideYen { get; } = new(
        id: RuleIdentifiers.YenInCommentShouldBeNarrow,
        title: "'￥' should be narrow",
        messageFormat: "Full-width '￥' is used in a comment",
        category: "Style",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static readonly ImmutableArray<DiagnosticDescriptor> Rules =
    [
        RuleNarrowKana,
        RuleWideAlphabet,
        RuleWideNumeric,
        RuleWideSpace,
        RuleWideExclamation,
        RuleWideQuotationMark,
        RuleWideSharp,
        RuleWideDollar,
        RuleWidePercent,
        RuleWideAmpersand,
        RuleWideApostrophe,
        RuleWideParenthesis,
        RuleWideAsterisk,
        RuleWidePlus,
        RuleWideComma,
        RuleWideHyphen,
        RuleWideDot,
        RuleWideSlash,
        RuleWideColon,
        RuleWideSemicolon,
        RuleWideLessThan,
        RuleWideEquals,
        RuleWideGreaterThan,
        RuleWideQuestion,
        RuleWideAtMark,
        RuleWideSquareBracket,
        RuleWideBackslash,
        RuleWideCaret,
        RuleWideUnderscore,
        RuleWideBacktick,
        RuleWideCurlyBracket,
        RuleWideVerticalBar,
        RuleWideTilde,
        RuleWideYen,
        RuleWideSingleQuotation,
        RuleWideDoubleQuotation,
        RuleWideMinus
    ];

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => Rules;

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxTreeAction(AnalyzeComment);
    }

    private static void AnalyzeComment(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetCompilationUnitRoot(context.CancellationToken);

        string? source = null;
        foreach (var trivia in root.DescendantTrivia())
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            if (trivia.IsDirective)
            {
                source ??= context.Tree.GetText(context.CancellationToken).ToString();
                if (source.AsSpan(trivia.SpanStart, trivia.Span.Length).IndexOf("//".AsSpan()) < 0)
                {
                    continue;
                }

                foreach (var directiveTrivia in trivia.GetStructure()!.DescendantTrivia())
                {
                    AnalyzeTrivia(context, directiveTrivia, ref source);
                }
            }
            else
            {
                AnalyzeTrivia(context, trivia, ref source);
            }
        }
    }

    private static void AnalyzeTrivia(SyntaxTreeAnalysisContext context, SyntaxTrivia trivia, ref string? source)
    {
        var kind = trivia.Kind();
        if ((kind != SyntaxKind.MultiLineCommentTrivia) &&
            (kind != SyntaxKind.SingleLineCommentTrivia) &&
            (kind != SyntaxKind.SingleLineDocumentationCommentTrivia) &&
            (kind != SyntaxKind.MultiLineDocumentationCommentTrivia))
        {
            return;
        }

        source ??= context.Tree.GetText(context.CancellationToken).ToString();
        CheckRules(context, trivia.SpanStart, source.AsSpan(trivia.SpanStart, trivia.Span.Length));
    }

    private static void CheckRules(SyntaxTreeAnalysisContext context, int offset, ReadOnlySpan<char> range)
    {
        var current = default(DiagnosticDescriptor);
        var start = 0;
        for (var i = 0; i < range.Length; i++)
        {
            if ((i & 0x3FFF) == 0)
            {
                context.CancellationToken.ThrowIfCancellationRequested();
            }

            var rule = FindRule(range[i]);
            if (ReferenceEquals(rule, current))
            {
                continue;
            }

            if (current is not null)
            {
                Report(context, current, offset + start, i - start);
            }

            current = rule;
            start = i;
        }

        if (current is not null)
        {
            Report(context, current, offset + start, range.Length - start);
        }
    }

    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor rule, int start, int length) =>
        context.ReportDiagnostic(Diagnostic.Create(rule, Location.Create(context.Tree, new TextSpan(start, length))));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static DiagnosticDescriptor? FindRule(char c) =>
        c switch
        {
            >= '\uFF61' and <= '\uFF9F' => RuleNarrowKana,
            (>= 'Ａ' and <= 'Ｚ') or (>= 'ａ' and <= 'ｚ') => RuleWideAlphabet,
            >= '０' and <= '９' => RuleWideNumeric,
            '　' => RuleWideSpace,
            '‘' or '’' => RuleWideSingleQuotation,
            '“' or '”' => RuleWideDoubleQuotation,
            '\u2212' => RuleWideMinus,
            '！' => RuleWideExclamation,
            '＂' => RuleWideQuotationMark,
            '＃' => RuleWideSharp,
            '＄' => RuleWideDollar,
            '％' => RuleWidePercent,
            '＆' => RuleWideAmpersand,
            '＇' => RuleWideApostrophe,
            '（' or '）' => RuleWideParenthesis,
            '＊' => RuleWideAsterisk,
            '＋' => RuleWidePlus,
            '，' => RuleWideComma,
            '－' => RuleWideHyphen,
            '．' => RuleWideDot,
            '／' => RuleWideSlash,
            '：' => RuleWideColon,
            '；' => RuleWideSemicolon,
            '＜' => RuleWideLessThan,
            '＝' => RuleWideEquals,
            '＞' => RuleWideGreaterThan,
            '？' => RuleWideQuestion,
            '＠' => RuleWideAtMark,
            '［' or '］' => RuleWideSquareBracket,
            '＼' => RuleWideBackslash,
            '＾' => RuleWideCaret,
            '＿' => RuleWideUnderscore,
            '｀' => RuleWideBacktick,
            '｛' or '｝' => RuleWideCurlyBracket,
            '｜' => RuleWideVerticalBar,
            '～' or '\u301C' or '￣' => RuleWideTilde,
            '￥' => RuleWideYen,
            _ => null
        };
}
