using Avalonia;
using System.Collections.Generic;
using Avalonia.Media;

namespace PiecewiseFunctionApp.Models;

public class GraphSegment
{
    public IReadOnlyList<Point> Points { get; }
    public IBrush Color { get; }

    public GraphSegment(IReadOnlyList<Point> points, IBrush color)
    {
        Points = points;
        Color = color;
    }
}

