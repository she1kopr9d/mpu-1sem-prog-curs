using Avalonia;
using System.Collections.Generic;
using Avalonia.Media;

namespace PiecewiseFunctionApp.Models;

public class Asymptote
{
    public double X { get; }
    public IBrush Color { get; }

    public Asymptote(double x)
    {
        X = x;
        Color = Brushes.Red;
    }
}