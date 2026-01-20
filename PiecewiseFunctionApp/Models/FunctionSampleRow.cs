namespace PiecewiseFunctionApp.Models;

public sealed class FunctionSampleRow
{
    public string X { get; }
    public double? Y { get; }

    public string YText { get; } = string.Empty;

    public string Note { get; } = string.Empty;

    public FunctionSampleRow(double x, double? y, string yText, string note)
    {
        X = x.ToString("F1");
        Y = y;
        YText = yText ?? "NaN";
        Note = note;
    }
}


