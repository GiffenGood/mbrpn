namespace MBRPN.Engine.Help;

/// <param name="Keys">Keystrokes of the example, in the form that <see cref="KeySequence"/>
/// reads. The walkthrough asks for the same keys, with any number in place of the example's.</param>
/// <param name="Display">What the display shows after them in the example.</param>
/// <param name="Text">What the step does, for any numbers.</param>
public sealed record HelpStep(string Keys, string Display, string Text);

/// <summary>A how-to: a walkthrough, and an example of it with real numbers.</summary>
public sealed record HelpTopic(string Title, string Intro, string Example, params HelpStep[] Steps)
{
    /// <summary>Fixed-width text shown below the intro.</summary>
    public string? Diagram { get; init; }
}

/// <summary>The how-tos of the help panel. The tests key every example in and check its results.</summary>
public static class HelpTopics
{
    public static readonly IReadOnlyList<HelpTopic> All =
    [
        new("How RPN works",
            "Type the numbers first, then the operation. ENTER separates two numbers typed in a row. There is no = key and there are no brackets.",
            "(3 + 4) × 5",
            new("3 ENTER", "3.00", "First number"),
            new("4 +", "7.00", "Second number, then add it"),
            new("5 ×", "35.00", "Multiply the result, which is still there")),

        new("The stack",
            "Last in, first out, but drawn upside down and only four deep. New numbers go in at the bottom (X, the display) and push the others up. A fifth number pushes the oldest off the top (T), and it is lost.",
            "1, 2, 3, 4, then + as in the diagram",
            new("1 ENTER", "1.00", "First number"),
            new("2 ENTER", "2.00", "Second number: the first moves up"),
            new("3 ENTER", "3.00", "Third number"),
            new("4 +", "7.00", "Fourth number, then Y + X. The sum goes in X, the others drop down, and T keeps its number"),
            new("R↓ R↓ R↓ R↓", "7.00", "Look at Y, Z and T, and come back to X"),
            new("x≷y", "2.00", "Swap X and Y"),
            new("g LSTx", "4.00", "Bring back the X from before the +"))
        {
            Diagram = """
                            1 2 3 4   then +
                T  top         1        1
                Z              2        1
                Y              3        2
                X  display     4        7
                """,
        },

        new("Percentages",
            "The first number stays in Y, so you can go on with it.",
            "200 plus 15%, the change from 50 to 65, and 20 as a share of 80",
            new("200 ENTER", "200.00", "Base amount"),
            new("15 %", "30.00", "Percentage of it"),
            new("+", "230.00", "Add it on, or − to take it off"),
            new("50 ENTER", "50.00", "Old value"),
            new("65 Δ%", "30.00", "New value: percent change"),
            new("80 ENTER", "80.00", "Total"),
            new("20 %T", "25.00", "Part: percent of the total")),

        new("Loan payment",
            "Store what you know in n, i, PV, PMT and FV, in any order, then press the key for what you want to know. Money you receive is positive, money you pay is negative.",
            "300,000 over 30 years at 6.5%, paid monthly",
            new("f CLEAR_FIN", "0.00", "Start a new problem"),
            new("g END", "0.00", "Payments at the end of the month"),
            new("30 g 12x", "360.00", "Years, stored as months"),
            new("6.5 g 12÷", "0.54", "Yearly rate, stored as monthly"),
            new("300000 PV", "300,000.00", "Loan amount"),
            new("PMT", "-1,896.20", "Calculate the payment")),

        new("Loan interest and balance (amortization)",
            "AMORT splits a number of payments into interest and principal. Press it again for the next ones.",
            "First year of 300,000 at 6.5%, paying 1,896.20 a month",
            new("f CLEAR_FIN", "0.00", "Start a new problem"),
            new("g END", "0.00", "Payments at the end of the month"),
            new("6.5 g 12÷", "0.54", "Yearly rate, stored as monthly"),
            new("300000 PV", "300,000.00", "Loan amount"),
            new("1896.20 CHS PMT", "-1,896.20", "Payment, negative because you pay it"),
            new("12 f AMORT", "-19,401.28", "Number of payments: interest in them"),
            new("x≷y", "-3,353.12", "Principal paid off"),
            new("RCL PV", "296,646.88", "Balance still owed")),

        new("Savings",
            "What regular deposits grow to. To start with an amount you already have, store it as a negative PV before the last step.",
            "200 a month for 10 years at 5%",
            new("f CLEAR_FIN", "0.00", "Start a new problem"),
            new("g END", "0.00", "Deposits at the end of the month"),
            new("10 g 12x", "120.00", "Years, stored as months"),
            new("5 g 12÷", "0.42", "Yearly rate, stored as monthly"),
            new("200 CHS PMT", "-200.00", "Deposit, negative because you pay it"),
            new("FV", "31,056.46", "Calculate the value at the end")),

        new("Investment: NPV and IRR",
            "Store what you invest, then what comes back each year. Press g CFj once for each year. Cash flows use the storage registers.",
            "10,000 now returns 3,000, 4,000 and 5,000",
            new("10000 CHS g CF0", "-10,000.00", "What you invest, negative"),
            new("3000 g CFj", "3,000.00", "Year 1"),
            new("4000 g CFj", "4,000.00", "Year 2"),
            new("5000 g CFj", "5,000.00", "Year 3, and so on"),
            new("f IRR", "8.90", "Rate of return, % a year"),
            new("8 i", "8.00", "Rate you want"),
            new("f NPV", "176.29", "Net present value: positive if it returns more than that")),

        new("Bond price",
            "For bonds that pay interest twice a year. Dates are MM.DDYYYY.",
            "5% coupon, bought January 15, 2027, due June 15, 2036, to yield 6%",
            new("g M.DY", "0.00", "Month first in dates"),
            new("6 i", "6.00", "Yield"),
            new("5 PMT", "5.00", "Coupon rate"),
            new("1.152027 ENTER", "1.15", "Settlement date"),
            new("6.152036 f PRICE", "92.88", "Maturity date: price per 100"),
            new("+", "93.31", "Add the accrued interest")),

        new("Depreciation",
            "Straight-line depreciation. SOYD and DB work the same way, but DB also needs its factor in i, such as 200.",
            "Costs 10,000, lasts 5 years, then worth 1,000",
            new("f CLEAR_FIN", "0.00", "Start a new problem"),
            new("10000 PV", "10,000.00", "Cost"),
            new("1000 FV", "1,000.00", "Salvage value"),
            new("5 n", "5.00", "Life in years"),
            new("1 f SL", "1,800.00", "Year: depreciation in it"),
            new("x≷y", "7,200.00", "Left to depreciate")),

        new("Dates",
            "Type dates as MM.DDYYYY, or as DD.MMYYYY after g D.MY.",
            "90 days after January 15, 2027, and days from July 4 to December 25, 2026",
            new("g M.DY", "0.00", "Month first"),
            new("1.152027 ENTER", "1.15", "Start date"),
            new("90 g DATE", "4,15,2027 4", "Days: the new date, and its weekday (1 is Monday)"),
            new("7.042026 ENTER", "7.04", "First date"),
            new("12.252026 g ΔDYS", "174.00", "Second date: days between them")),

        new("Statistics and trends",
            "Key each pair as y ENTER x, as many as you have. The data uses registers 1 to 6.",
            "Units made in 2, 4 and 6 hours: 20, 35 and 56",
            new("f CLEAR_Σ", "0.00", "Clear old data"),
            new("20 ENTER", "20.00", "First y"),
            new("2 Σ+", "1.00", "First x"),
            new("35 ENTER", "35.00", "Second y"),
            new("4 Σ+", "2.00", "Second x"),
            new("56 ENTER", "56.00", "Third y"),
            new("6 Σ+", "3.00", "Third x, and so on"),
            new("g x̄", "4.00", "Average x"),
            new("x≷y", "37.00", "Average y"),
            new("8 g ŷ,r", "73.00", "Any x: the y to expect")),

        new("Storage registers",
            "There are 20: 0 to 9 and .0 to .9. They keep their numbers when you close the page.",
            "Store 45, add 5, recall",
            new("45 STO 1", "45.00", "Store a number in register 1"),
            new("5 STO + 1", "5.00", "Add a number to it"),
            new("RCL 1", "50.00", "Recall it")),

        new("Decimals",
            "The display rounds, but the calculator keeps 10 digits.",
            "2 ÷ 3",
            new("2 ENTER", "2.00", "First number"),
            new("3 ÷", "0.67", "Divide by the second"),
            new("f 4", "0.6667", "Four decimals"),
            new("f .", "6.666667-01", "Scientific notation"),
            new("f 2", "0.67", "Back to two decimals"),
            new("f CLEAR_PREFIX", "6666666667", "All 10 digits, until the next key")),

        new("Programs",
            "A program replays keys. This one adds a percentage to X. It replaces the program you have.",
            "Add 8% tax to 100, then to 250",
            new("f P/R", "00-", "Program mode: keys are recorded"),
            new("f CLEAR_PRGM", "00-", "Erase the old program"),
            new("8 %", "02-      25", "Percentage. The display shows the line and the key’s row and column"),
            new("+", "03-      40", "Add it on"),
            new("f P/R", "0.00", "Back to calculating"),
            new("100 R/S", "108.00", "Type an amount and run it"),
            new("250 R/S", "270.00", "And another")),
    ];
}
