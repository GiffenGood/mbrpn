using MBRPN.Engine.Keys;

namespace MBRPN.Engine.Help;

/// <summary>
/// Follows the user through the steps of a topic with their own numbers. Keys that are not
/// part of the current step are let through, so a number can also be calculated on the way.
/// </summary>
public sealed class Walkthrough(HelpTopic topic)
{
    private readonly IReadOnlyList<IReadOnlyList<KeyCap>> _steps =
        topic.Steps.Select(s => KeySequence.Parse(s.Keys)).ToList();
    private int _cap;       // stays at a number until the key after it
    private bool _typed;    // that number has been started
    private bool _signed;   // and its sign changed

    public HelpTopic Topic { get; } = topic;

    /// <summary>Index of the current step; equal to the number of steps when finished.</summary>
    public int Step { get; private set; }

    /// <summary>Index of the key cap to press next in the current step.</summary>
    public int Cap => _typed ? AfterNumber : _cap;

    public bool Finished => Step == _steps.Count;

    public IReadOnlyList<KeyCap> Caps(int step) => _steps[step];

    /// <summary>The key to point out on the keyboard; none while a number is to be typed.</summary>
    public KeyId? NextKey =>
        Finished || _steps[Step][Cap].Kind == KeyCapKind.Number ? null : _steps[Step][Cap].Keys[0];

    public void GoTo(int step)
    {
        Step = step;
        MoveTo(0);
    }

    /// <summary>Takes a key that the calculator has just carried out.</summary>
    public void Press(KeyId key)
    {
        if (Finished) return;
        var caps = _steps[Step];
        if (!TryAdvance(caps, key) && caps[_cap].Kind != KeyCapKind.Number)
        {
            // Not the expected key: go back to where this step can be picked up, and see
            // whether the key fits there.
            int restart = _cap;
            while (restart > 0 && caps[restart].Kind != KeyCapKind.Number) restart--;
            MoveTo(restart);
            TryAdvance(caps, key);
        }
        if (_cap == caps.Count) GoTo(Step + 1);
    }

    private bool TryAdvance(IReadOnlyList<KeyCap> caps, KeyId key)
    {
        if (caps[_cap].Kind == KeyCapKind.Number)
        {
            // CHS counts as part of the number, since more digits can follow it.
            if (key != KeyId.CHS && caps[AfterNumber].Keys[0] == key)
            {
                MoveTo(AfterNumber + 1);
                return true;
            }
            _typed = key != KeyId.CLx;
            _signed = _typed && _signed != (key == KeyId.CHS);
            return false;
        }
        if (caps[_cap].Keys[0] != key) return false;
        MoveTo(_cap + 1);
        return true;
    }

    /// <summary>The cap that ends the number. A CHS that has been pressed already is passed over.</summary>
    private int AfterNumber =>
        _signed && _steps[Step][_cap + 1].Keys[0] == KeyId.CHS ? _cap + 2 : _cap + 1;

    private void MoveTo(int cap)
    {
        _cap = cap;
        _typed = _signed = false;
    }
}
