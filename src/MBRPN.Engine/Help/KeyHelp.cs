using MBRPN.Engine.Core;
using MBRPN.Engine.Keys;

namespace MBRPN.Engine.Help;

/// <summary>What one function of a key does. X is the displayed number, Y the one entered before it.</summary>
public sealed record FnHelp(string Title, string Text);

public static class KeyHelp
{
    private static readonly FnHelp Digit = new("Digit", "Types a digit.");

    private static readonly Dictionary<Fn, FnHelp> ByFn = new()
    {
        // Entry
        [Fn.Point] = new("Decimal point", "Types the decimal point."),
        [Fn.Chs] = new("Change sign", "Makes X negative or positive. After EEX it changes the sign of the exponent."),
        [Fn.Eex] = new("Enter exponent", "Types a power of ten: 1.5 EEX 6 is 1,500,000."),
        [Fn.Enter] = new("Enter", "Ends the number and copies it to Y, so you can type the next one."),
        [Fn.CLx] = new("Clear X", "Sets X to zero. The rest of the stack stays."),

        // Stack
        [Fn.RollDown] = new("Roll down", "Moves every number in the stack down one place. X goes to the top. Press it four times to see the whole stack."),
        [Fn.XExchangeY] = new("Exchange X and Y", "Swaps the last two numbers. Many functions leave a second result in Y, and this shows it."),
        [Fn.LastX] = new("Last X", "Brings back the X from before the last calculation, to undo a mistake or use it again."),

        // Math
        [Fn.Add] = new("Add", "Y + X."),
        [Fn.Subtract] = new("Subtract", "Y − X."),
        [Fn.Multiply] = new("Multiply", "Y × X."),
        [Fn.Divide] = new("Divide", "Y ÷ X."),
        [Fn.YtoX] = new("Power", "Y raised to the power X."),
        [Fn.Reciprocal] = new("Reciprocal", "1 ÷ X."),
        [Fn.Sqrt] = new("Square root", "Square root of X."),
        [Fn.Exp] = new("Exponential", "e raised to the power X."),
        [Fn.Ln] = new("Natural logarithm", "Natural logarithm of X."),
        [Fn.Factorial] = new("Factorial", "1 × 2 × … × X."),
        [Fn.Frac] = new("Fraction part", "Keeps only what is after the decimal point."),
        [Fn.Intg] = new("Integer part", "Drops what is after the decimal point."),
        [Fn.Round] = new("Round", "Rounds X to the decimals shown. Without it, the hidden digits stay in the calculation."),

        // Percent
        [Fn.Percent] = new("Percent", "X percent of Y. Y stays, so + or − then adds or takes off the percentage."),
        [Fn.DeltaPercent] = new("Percent change", "Change from Y to X, in percent of Y."),
        [Fn.PercentT] = new("Percent of total", "X as a percentage of the total in Y."),

        // Display
        [Fn.Fix] = new("Decimals", "Shows this many decimals. Calculations keep all 10 digits."),
        [Fn.Scientific] = new("Scientific notation", "Shows a number and a power of ten. Press f and a digit to go back."),
        [Fn.ClearPrefix] = new("Clear prefix", "Cancels f, g, STO, RCL or GTO, and shows all 10 digits of X until the next key."),

        // Storage
        [Fn.Sto] = new("Store", "Copies X to a register: STO 0–9 or STO . 0–9. With + − × ÷ before the digit, it calculates in the register. STO EEX turns C on or off, for compound interest in an odd first period."),
        [Fn.Rcl] = new("Recall", "Brings back a register: RCL 0–9 or RCL . 0–9. Also n, i, PV, PMT and FV, and RCL g CFj or Nj for cash flows."),

        // Financial
        [Fn.NKey] = new("Number of periods", "After a number, stores it as n. Otherwise calculates n from i, PV, PMT and FV, rounded up to a whole period."),
        [Fn.IKey] = new("Interest rate", "After a number, stores it as the percent per period. Otherwise calculates the rate. For a yearly rate paid monthly, use g 12÷."),
        [Fn.PvKey] = new("Present value", "After a number, stores the amount at the start, such as the loan. Otherwise calculates it. Money you pay is negative."),
        [Fn.PmtKey] = new("Payment", "After a number, stores the payment per period. Otherwise calculates it. Money you pay is negative."),
        [Fn.FvKey] = new("Future value", "After a number, stores the amount at the end. Otherwise calculates it. Money you pay is negative."),
        [Fn.Times12] = new("Years to months", "Multiplies X by 12 and stores it in n."),
        [Fn.Divide12] = new("Yearly to monthly rate", "Divides X by 12 and stores it in i."),
        [Fn.BeginMode] = new("Payments at the beginning", "Payments are due at the start of each period, as in a lease. BEGIN shows."),
        [Fn.EndMode] = new("Payments at the end", "Payments are due at the end of each period, as in most loans."),
        [Fn.ClearFin] = new("Clear financial registers", "Sets n, i, PV, PMT and FV to zero. Do this before a new problem."),
        [Fn.Amort] = new("Amortize", "Pays the next X payments of the loan. Shows the interest, with the principal in Y and the balance in PV."),
        [Fn.SimpleInterest] = new("Simple interest", "Uses days in n, yearly rate in i and amount in PV. Shows interest on a 360-day year. For 365 days, press R↓ x≷y."),
        [Fn.CashFlow0] = new("First cash flow", "Stores X as the cash flow at the start. What you invest is negative."),
        [Fn.CashFlowJ] = new("Next cash flow", "Stores X as the next cash flow, up to 20. They use registers 0 to .9 and FV."),
        [Fn.CashFlowNj] = new("Repeat cash flow", "Says that the last cash flow happens X times in a row, up to 99."),
        [Fn.Npv] = new("Net present value", "Value today of the stored cash flows, at the rate in i."),
        [Fn.Irr] = new("Internal rate of return", "The rate per period at which the stored cash flows are worth zero today."),
        [Fn.Price] = new("Bond price", "Put the yield in i and the coupon rate in PMT, then key settlement date ENTER maturity date. Accrued interest is in Y."),
        [Fn.Ytm] = new("Bond yield to maturity", "Put the price in PV and the coupon rate in PMT, then key settlement date ENTER maturity date."),
        [Fn.DepreciationSl] = new("Straight-line depreciation", "Depreciation in year X, from cost in PV, salvage value in FV and life in n. What is left to depreciate is in Y."),
        [Fn.DepreciationSoyd] = new("Sum-of-the-years’-digits depreciation", "Depreciation in year X, from cost in PV, salvage value in FV and life in n. What is left to depreciate is in Y."),
        [Fn.DepreciationDb] = new("Declining-balance depreciation", "Depreciation in year X, from cost in PV, salvage value in FV, life in n and the factor in i (200 for double). What is left to depreciate is in Y."),

        // Dates
        [Fn.Date] = new("Date", "The date X days after the date in Y. The digit at the right is the weekday: 1 is Monday, 7 is Sunday."),
        [Fn.DeltaDays] = new("Days between dates", "Actual days from the date in Y to the date in X. The count for 30-day months is in Y."),
        [Fn.SetDmy] = new("Day first", "Dates are typed DD.MMYYYY. D.MY shows."),
        [Fn.SetMdy] = new("Month first", "Dates are typed MM.DDYYYY."),

        // Statistics
        [Fn.SigmaPlus] = new("Add data", "Adds a data point and shows how many there are. For pairs, key y ENTER x. Uses registers 1 to 6."),
        [Fn.SigmaMinus] = new("Remove data", "Takes out a data point: key the wrong values again, then this."),
        [Fn.Mean] = new("Average", "Average of the x values. The average of the y values is in Y."),
        [Fn.WeightedMean] = new("Weighted average", "For data keyed as value ENTER weight Σ+."),
        [Fn.StdDev] = new("Standard deviation", "Sample standard deviation of the x values. The one for y is in Y."),
        [Fn.EstimateX] = new("Estimate x", "Estimates x for the y you typed, on the best-fit line. The correlation r is in Y."),
        [Fn.EstimateY] = new("Estimate y", "Estimates y for the x you typed, on the best-fit line. The correlation r is in Y."),
        [Fn.ClearSigma] = new("Clear statistics", "Clears registers 1 to 6 and the stack. Do this before new data."),
        [Fn.ClearReg] = new("Clear registers", "Clears all storage and financial registers and the stack. The program stays."),

        // Programming
        [Fn.ProgramRun] = new("Program / Run", "Turns program mode on or off. While PRGM shows, keys are recorded, not carried out."),
        [Fn.RunStop] = new("Run / Stop", "Starts the program. In a program, stops it so you can read or type a number."),
        [Fn.Pse] = new("Pause", "In a program, shows X for about a second."),
        [Fn.Sst] = new("Single step", "Runs one program line. In program mode, moves to the next line."),
        [Fn.Bst] = new("Back step", "Moves back one program line."),
        [Fn.Gto] = new("Go to line", "Type a two-digit line number. In a program, jumps there. To move without recording it, press . before the number."),
        [Fn.XLessOrEqualY] = new("Test x ≤ y", "In a program, does the next line if X ≤ Y and skips it if not."),
        [Fn.XEqualZero] = new("Test x = 0", "In a program, does the next line if X is zero and skips it if not."),
        [Fn.Mem] = new("Memory", "Shows program lines available (P) and storage registers left (r)."),
        [Fn.ClearPrgm] = new("Clear program", "In program mode, erases the program. Otherwise goes back to its start."),

        [Fn.OnOff] = new("On / Off", "Turns the display off or on. Everything is kept."),
        [Fn.PrefixF] = new("Teal functions", "Press f, then a key, for the teal function above it."),
        [Fn.PrefixG] = new("Violet functions", "Press g, then a key, for the violet function on it."),
    };

    public static FnHelp For(Fn fn) => fn is >= Fn.Digit0 and <= Fn.Digit9 ? Digit : ByFn[fn];

    public static string For(CalcError error) => error switch
    {
        CalcError.Math => "This can’t be calculated, such as dividing by zero or the square root of a negative number.",
        CalcError.StorageOverflow => "The result is too large for the register, or you divided it by zero.",
        CalcError.Statistics => "There isn’t enough data for this. Add more with Σ+.",
        CalcError.IrrAmbiguous => "The cash flows may have more than one rate of return, so none is shown.",
        CalcError.Memory => "That program line doesn’t exist, or program memory is full.",
        CalcError.CompoundInterest => "No answer fits these values. Check that money paid is negative and money received is positive.",
        CalcError.StorageRegister => "That register isn’t available, or the cash flow or its repeat count is out of range. Long programs use up registers: see g MEM.",
        CalcError.IrrNoSolution => "The cash flows need at least one negative and one positive amount.",
        CalcError.Calendar => "That isn’t a valid date. Type MM.DDYYYY, or DD.MMYYYY when D.MY shows.",
        _ => "The calculator’s self-test failed.",
    };
}
