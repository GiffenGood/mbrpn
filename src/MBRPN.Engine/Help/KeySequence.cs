using System.Globalization;
using MBRPN.Engine.Keys;

namespace MBRPN.Engine.Help;

/// <summary>Number is one to type, for which a walkthrough takes any other. A digit that names a
/// register, a line or the decimals is Plain, since it is part of the operation.</summary>
public enum KeyCapKind { Number, Plain, F, G }

/// <summary>One piece of a keystroke listing: a typed number or a key, with its legend.</summary>
public sealed record KeyCap(string Text, KeyCapKind Kind, IReadOnlyList<KeyId> Keys);

/// <summary>
/// Reads the keystroke listings in the help, such as <c>"30 g 12x"</c>. Items are separated
/// by spaces: a number, or a legend as printed on the key, with <c>_</c> for a space inside
/// the legend (<c>f CLEAR_FIN</c>). A shifted legend follows its f or g.
/// </summary>
public static class KeySequence
{
    public static IReadOnlyList<KeyCap> Parse(string listing)
    {
        var caps = new List<KeyCap>();
        var shift = KeyCapKind.Plain;
        bool argument = false;
        foreach (string item in listing.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string text = item.Replace('_', ' ');
            KeyCap cap = Shifted(text, shift) ?? Number(text, argument) ?? Plain(text)
                ?? throw new FormatException($"No key '{text}' in \"{listing}\"");
            caps.Add(cap);
            shift = cap.Keys[^1] switch
            {
                KeyId.F => KeyCapKind.F,
                KeyId.G => KeyCapKind.G,
                _ => KeyCapKind.Plain,
            };
            argument = cap.Keys[^1] is KeyId.F or KeyId.STO or KeyId.RCL
                || (cap.Kind == KeyCapKind.G && cap.Text == "GTO")
                || (argument && cap.Keys[^1] is (KeyId.Add or KeyId.Subtract or KeyId.Multiply or KeyId.Divide or KeyId.Point));
        }
        return caps;
    }

    private static KeyCap? Shifted(string text, KeyCapKind shift)
    {
        if (shift == KeyCapKind.Plain) return null;
        KeyDef? def = KeyboardMap.Keys.FirstOrDefault(k => (shift == KeyCapKind.F ? k.FLabel : k.GLabel) == text);
        return def is null ? null : new KeyCap(text, shift, [def.Id]);
    }

    private static KeyCap? Number(string text, bool argument)
    {
        if (!text.Any(char.IsAsciiDigit) || !text.All(c => char.IsAsciiDigit(c) || c == '.')) return null;
        return new KeyCap(text, argument ? KeyCapKind.Plain : KeyCapKind.Number,
            text.Select(c => Find(c.ToString(CultureInfo.InvariantCulture))!.Id).ToList());
    }

    private static KeyCap? Plain(string text) => Find(text) is { } def
        ? new KeyCap(text, def.Id switch { KeyId.F => KeyCapKind.F, KeyId.G => KeyCapKind.G, _ => KeyCapKind.Plain }, [def.Id])
        : null;

    private static KeyDef? Find(string label) => KeyboardMap.Keys.FirstOrDefault(k => k.PrimaryLabel == label);
}
