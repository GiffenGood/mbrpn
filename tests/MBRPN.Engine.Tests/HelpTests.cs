using MBRPN.Engine;
using MBRPN.Engine.Core;
using MBRPN.Engine.Help;
using MBRPN.Engine.Keys;
using Xunit;

namespace MBRPN.Engine.Tests;

public class HelpTests
{
    public static TheoryData<string> Topics => new(HelpTopics.All.Select(t => t.Title));

    /// <summary>Keys the example into a new calculator, exactly as the help panel shows it.</summary>
    [Theory, MemberData(nameof(Topics))]
    public void ExampleGivesTheResultsShown(string title)
    {
        HelpTopic topic = HelpTopics.All.Single(t => t.Title == title);
        var engine = new CalculatorEngine();
        var expected = topic.Steps.Select(s => $"{s.Keys} -> {s.Display}");
        var actual = topic.Steps.Select(s =>
        {
            foreach (KeyId key in KeySequence.Parse(s.Keys).SelectMany(c => c.Keys)) engine.Press(key);
            engine.RunToHalt();
            return $"{s.Keys} -> {engine.DisplayText.Trim()}";
        });
        Assert.Equal(string.Join('\n', expected), string.Join('\n', actual));
    }

    /// <summary>Follows each walkthrough with the example's numbers and with others.</summary>
    [Theory, MemberData(nameof(Topics))]
    public void WalkthroughAdvancesWithTheKeys(string title)
    {
        HelpTopic topic = HelpTopics.All.Single(t => t.Title == title);
        foreach (bool ownNumbers in new[] { false, true })
        {
            var walk = new Walkthrough(topic);
            for (int step = 0; step < topic.Steps.Length; step++)
            {
                foreach (KeyCap cap in walk.Caps(step))
                {
                    Assert.Equal(step, walk.Step);
                    Assert.Same(cap, walk.Caps(step)[walk.Cap]);
                    if (cap.Kind != KeyCapKind.Number) Assert.Equal(cap.Keys[0], walk.NextKey);
                    else Assert.Null(walk.NextKey);
                    foreach (KeyId key in cap.Kind == KeyCapKind.Number && ownNumbers ? [KeyId.D7, KeyId.Point, KeyId.D9] : cap.Keys)
                        walk.Press(key);
                }
            }
            Assert.True(walk.Finished);
        }
    }

    private static Walkthrough Start(params string[] keys) =>
        new Walkthrough(new HelpTopic("", "", "", keys.Select(k => new HelpStep(k, "", "")).ToArray()));

    private static void Press(Walkthrough walk, params KeyId[] keys)
    {
        foreach (KeyId key in keys) walk.Press(key);
    }

    [Fact]
    public void WalkthroughAllowsWorkingOutANumber()
    {
        var walk = Start("300000 PV", "PMT");
        Press(walk, KeyId.D9, KeyId.Enter, KeyId.D2, KeyId.Percent, KeyId.Subtract);
        Assert.Equal((0, KeyId.PV), (walk.Step, walk.NextKey!.Value));
        Press(walk, KeyId.PV);
        Assert.Equal(1, walk.Step);
    }

    [Fact]
    public void WalkthroughRecoversFromAWrongKey()
    {
        var walk = Start("30 g 12x", "PMT");
        Press(walk, KeyId.D3, KeyId.G, KeyId.D8);              // g END instead of g 12x
        Assert.Equal((0, KeyId.G), (walk.Step, walk.NextKey!.Value));
        Press(walk, KeyId.G, KeyId.G, KeyId.N);
        Assert.Equal(1, walk.Step);
    }

    [Fact]
    public void WalkthroughTakesTheSignAtAnyPlaceButAsksForIt()
    {
        var walk = Start("200 CHS PMT", "FV");
        Press(walk, KeyId.D2, KeyId.CHS, KeyId.D0, KeyId.PMT);  // sign in the middle of the number
        Assert.Equal(1, walk.Step);
        walk.GoTo(0);
        Press(walk, KeyId.D2, KeyId.PMT);                       // sign forgotten
        Assert.Equal((0, KeyId.CHS), (walk.Step, walk.NextKey!.Value));
    }

    /// <summary>The two columns of the diagram in "The stack", and the number that it says is lost.</summary>
    [Fact]
    public void StackDiagramIsWhatTheStackHolds()
    {
        static decimal[] Stack(TestCalculator c) =>
            new[] { c.T, c.Z, c.Y, c.X }.Select(r => r.ToDecimal()).ToArray();

        var calc = new TestCalculator().Press("1", "ENTER", "2", "ENTER", "3", "ENTER", "4");
        Assert.Equal([1m, 2m, 3m, 4m], Stack(calc));
        calc.Press("+");
        Assert.Equal([1m, 1m, 2m, 7m], Stack(calc));

        calc = new TestCalculator().Press("1", "ENTER", "2", "ENTER", "3", "ENTER", "4", "ENTER", "5");
        Assert.Equal([2m, 3m, 4m, 5m], Stack(calc));
    }

    [Fact]
    public void EveryFunctionOnTheKeyboardHasHelp()
    {
        foreach (KeyDef key in KeyboardMap.Keys)
            foreach (Fn? fn in new[] { key.Primary, key.FShifted, key.GShifted })
                if (fn is { } f) Assert.NotEmpty(KeyHelp.For(f).Text);
    }

    [Fact]
    public void EngineReportsTheErrorOnTheDisplay()
    {
        var calc = new TestCalculator().Press("0", "1/x");
        Assert.Equal(CalcError.Math, calc.Engine.Error);
        calc.Press("CLx");
        Assert.Null(calc.Engine.Error);
    }
}
